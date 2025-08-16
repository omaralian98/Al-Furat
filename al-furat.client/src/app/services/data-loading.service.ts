import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, combineLatest } from 'rxjs';
import { map, switchMap, tap, shareReplay } from 'rxjs/operators';
import { PaginationParams } from './api.service';

export interface DataState<T> {
  data: T[];
  loading: boolean;
  error: string | null;
  totalCount: number;
  hasMore: boolean;
}

export interface LazyLoadOptions {
  pageSize: number;
  autoLoad?: boolean;
  cacheResults?: boolean;
  resetOnRefresh?: boolean;
}

@Injectable({
  providedIn: 'root'
})
export class DataLoadingService {
  private cache = new Map<string, any[]>();
  private cacheTimestamps = new Map<string, number>();
  private readonly CACHE_DURATION = 5 * 60 * 1000; // 5 minutes

  constructor() { }

  // Create a lazy loading data source
  createLazyDataSource<T>(
    loadFunction: (params: PaginationParams) => Observable<T[]>,
    options: LazyLoadOptions = { pageSize: 10, autoLoad: true, cacheResults: true, resetOnRefresh: true }
  ) {
    const dataSubject = new BehaviorSubject<DataState<T>>({
      data: [],
      loading: false,
      error: null,
      totalCount: 0,
      hasMore: true
    });

    let currentPage = 0;
    let isLoading = false;

    const loadData = (page: number = 0, append: boolean = false) => {
      if (isLoading) return;

      isLoading = true;
      dataSubject.next({
        ...dataSubject.value,
        loading: true,
        error: null
      });

      const params: PaginationParams = {
        page,
        pageSize: options.pageSize
      };

      loadFunction(params).pipe(
        tap(response => {
          const newData = append ? [...dataSubject.value.data, ...response] : response;
          const hasMore = response.length === options.pageSize;
          
          dataSubject.next({
            data: newData,
            loading: false,
            error: null,
            totalCount: newData.length,
            hasMore
          });

          if (options.cacheResults) {
            this.cacheData(`data_${page}`, response);
          }
        })
      ).subscribe({
        error: (error) => {
          dataSubject.next({
            ...dataSubject.value,
            loading: false,
            error: error.message || 'Failed to load data'
          });
        }
      });

      isLoading = false;
    };

    const loadMore = () => {
      if (dataSubject.value.hasMore && !dataSubject.value.loading) {
        currentPage++;
        loadData(currentPage, true);
      }
    };

    const refresh = () => {
      if (options.resetOnRefresh) {
        currentPage = 0;
        dataSubject.next({
          data: [],
          loading: false,
          error: null,
          totalCount: 0,
          hasMore: true
        });
      }
      loadData(0, false);
    };

    const reset = () => {
      currentPage = 0;
      dataSubject.next({
        data: [],
        loading: false,
        error: null,
        totalCount: 0,
        hasMore: true
      });
    };

    if (options.autoLoad) {
      loadData();
    }

    return {
      data$: dataSubject.asObservable(),
      loadMore,
      refresh,
      reset,
      loadData: (page?: number) => loadData(page, false)
    };
  }

  // Create a paginated data source
  createPaginatedDataSource<T>(
    loadFunction: (params: PaginationParams) => Observable<{ data: T[], totalCount: number }>,
    options: LazyLoadOptions = { pageSize: 10, autoLoad: true, cacheResults: true }
  ) {
    const dataSubject = new BehaviorSubject<DataState<T>>({
      data: [],
      loading: false,
      error: null,
      totalCount: 0,
      hasMore: false
    });

    let currentPage = 0;
    let isLoading = false;

    const loadPage = (page: number = 0) => {
      if (isLoading) return;

      isLoading = true;
      dataSubject.next({
        ...dataSubject.value,
        loading: true,
        error: null
      });

      const params: PaginationParams = {
        page,
        pageSize: options.pageSize
      };

      loadFunction(params).pipe(
        tap(response => {
          const hasMore = (page + 1) * options.pageSize < response.totalCount;
          
          dataSubject.next({
            data: response.data,
            loading: false,
            error: null,
            totalCount: response.totalCount,
            hasMore
          });

          if (options.cacheResults) {
            this.cacheData(`page_${page}`, response.data);
          }
        })
      ).subscribe({
        error: (error) => {
          dataSubject.next({
            ...dataSubject.value,
            loading: false,
            error: error.message || 'Failed to load data'
          });
        }
      });

      isLoading = false;
    };

    const nextPage = () => {
      if (dataSubject.value.hasMore && !dataSubject.value.loading) {
        currentPage++;
        loadPage(currentPage);
      }
    };

    const previousPage = () => {
      if (currentPage > 0 && !dataSubject.value.loading) {
        currentPage--;
        loadPage(currentPage);
      }
    };

    const goToPage = (page: number) => {
      if (page >= 0 && !dataSubject.value.loading) {
        currentPage = page;
        loadPage(currentPage);
      }
    };

    const refresh = () => {
      currentPage = 0;
      loadPage(0);
    };

    if (options.autoLoad) {
      loadPage();
    }

    return {
      data$: dataSubject.asObservable(),
      nextPage,
      previousPage,
      goToPage,
      refresh,
      currentPage: () => currentPage,
      totalPages: () => Math.ceil(dataSubject.value.totalCount / options.pageSize)
    };
  }

  // Cache management
  private cacheData<T>(key: string, data: T[]): void {
    this.cache.set(key, data);
    this.cacheTimestamps.set(key, Date.now());
  }

  private getCachedData<T>(key: string): T[] | null {
    const timestamp = this.cacheTimestamps.get(key);
    if (timestamp && Date.now() - timestamp < this.CACHE_DURATION) {
      return this.cache.get(key) || null;
    }
    return null;
  }

  clearCache(): void {
    this.cache.clear();
    this.cacheTimestamps.clear();
  }

  // Utility methods
  createSearchDataSource<T>(
    searchFunction: (term: string) => Observable<T[]>,
    options: LazyLoadOptions = { pageSize: 10, autoLoad: false, cacheResults: true }
  ) {
    const searchSubject = new BehaviorSubject<string>('');
    const dataSubject = new BehaviorSubject<DataState<T>>({
      data: [],
      loading: false,
      error: null,
      totalCount: 0,
      hasMore: false
    });

    const search = searchSubject.pipe(
      switchMap(term => {
        if (!term.trim()) {
          dataSubject.next({
            data: [],
            loading: false,
            error: null,
            totalCount: 0,
            hasMore: false
          });
          return [];
        }

        dataSubject.next({
          ...dataSubject.value,
          loading: true,
          error: null
        });

        return searchFunction(term).pipe(
          tap(results => {
            dataSubject.next({
              data: results,
              loading: false,
              error: null,
              totalCount: results.length,
              hasMore: false
            });
          })
        );
      })
    );

    return {
      search: (term: string) => searchSubject.next(term),
      data$: dataSubject.asObservable(),
      searchTerm$: searchSubject.asObservable()
    };
  }
} 
 
 
 