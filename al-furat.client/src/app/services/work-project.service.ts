import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from './api.service';
import { QueryParameters } from '../models/QueryParameters';
import { PagedResult } from '../models/PagedResult';
import {
  WorkProject,
  CreateWorkProject,
  UpdateWorkProject
} from '../models';

@Injectable({
  providedIn: 'root'
})
export class WorkProjectService extends ApiService {
  private BaseUrl: string = "/WorkProjects";

  getWorkProjects(param?: QueryParameters): Observable<PagedResult<WorkProject>> {
    let params = this.createHttpParams({ ...param });
    return this.get<PagedResult<WorkProject>>(this.BaseUrl, params);
  }

  getWorkProjectById(id: number): Observable<WorkProject> {
    return this.get<WorkProject>(`${this.BaseUrl}/${id}`);
  }

  createWorkProject(workProject: CreateWorkProject): Observable<WorkProject> {
    const formData = this.convertCreateToFormData(workProject);
    return this.post<WorkProject>(this.BaseUrl, formData);
  }

  updateWorkProject(workProject: UpdateWorkProject): Observable<WorkProject> {
    const formData = this.convertUpdateToFormData(workProject);
    return this.put<WorkProject>(`${this.BaseUrl}`, formData);
  }

  deleteWorkProject(id: number): Observable<void> {
    return this.delete<void>(`${this.BaseUrl}/${id}`);
  }

  private convertCreateToFormData(data: CreateWorkProject): FormData {
    const formData = new FormData();

    if (data.client) formData.append('client', data.client);
    if (data.dimensions) formData.append('dimensions', data.dimensions);
    if (data.durationInDays !== undefined && data.durationInDays !== null) {
      formData.append('durationInDays', data.durationInDays.toString());
    }
    if (data.completionDate) {
      formData.append('completionDate', new Date(data.completionDate).toISOString());
    }

    // Main Image (create)
    if (data.mainImage && 'file' in data.mainImage) {
      formData.append('mainImage.file', data.mainImage.file);
    }

    // Translations (create)
    if (data.translations && data.translations.length > 0) {
      data.translations.forEach((translation, i) => {
        formData.append(`Translations[${i}].LanguageCode`, translation.languageCode.toString());
        formData.append(`Translations[${i}].Title`, translation.title);
        if (translation.excerpt) formData.append(`Translations[${i}].Excerpt`, translation.excerpt);
        if (translation.description) formData.append(`Translations[${i}].Description`, translation.description);
        if (translation.technique) formData.append(`Translations[${i}].Technique`, translation.technique);
        if (translation.materials) formData.append(`Translations[${i}].Materials`, translation.materials);
        if (translation.location) formData.append(`Translations[${i}].Location`, translation.location);

        if (translation.contentBlocks && translation.contentBlocks.length > 0) {
          translation.contentBlocks.forEach((block, j) => {
            formData.append(`Translations[${i}].ContentBlocks[${j}].DisplayOrder`, block.displayOrder.toString());
            formData.append(`Translations[${i}].ContentBlocks[${j}].BlockType`, block.blockType.toString());
            if (block.content) {
              formData.append(`Translations[${i}].ContentBlocks[${j}].Content`, block.content);
            }
            if (block.image && 'file' in block.image) {
              formData.append(`Translations[${i}].ContentBlocks[${j}].Image.file`, block.image.file);
            }
          });
        }
      });
    }

    return formData;
  }

  private convertUpdateToFormData(data: UpdateWorkProject): FormData {
    const formData = new FormData();

    formData.append('id', data.id.toString());

    if (data.client) formData.append('client', data.client);
    if (data.dimensions) formData.append('dimensions', data.dimensions);
    if (data.durationInDays !== undefined && data.durationInDays !== null) {
      formData.append('durationInDays', data.durationInDays.toString());
    }
    if (data.completionDate) {
      formData.append('completionDate', new Date(data.completionDate).toISOString());
    }

    if (data.mainImage) {
      formData.append(`mainImage.id`, data.mainImage.id.toString());
      formData.append(`mainImage.url`, data.mainImage.url);
      formData.append(`mainImage.altText`, data.mainImage.altText?.toString() || '');
      formData.append(`mainImage.contentType`, data.mainImage.contentType);
      formData.append(`mainImage.caption`, data.mainImage.caption?.toString() || '');
    }

    if (data.mainImageToReplace && 'file' in data.mainImageToReplace) {
      formData.append('mainImageToReplace.file', data.mainImageToReplace.file);
    }

    // Translations (update)
    if (data.translations && data.translations.length > 0) {
      data.translations.forEach((translation, i) => {
        formData.append(`Translations[${i}].LanguageCode`, translation.languageCode.toString());
        formData.append(`Translations[${i}].Title`, translation.title);
        if (translation.excerpt) formData.append(`Translations[${i}].Excerpt`, translation.excerpt);
        if (translation.description) formData.append(`Translations[${i}].Description`, translation.description);
        if (translation.technique) formData.append(`Translations[${i}].Technique`, translation.technique);
        if (translation.materials) formData.append(`Translations[${i}].Materials`, translation.materials);
        if (translation.location) formData.append(`Translations[${i}].Location`, translation.location);

        if (translation.contentBlocks && translation.contentBlocks.length > 0) {
          translation.contentBlocks.forEach((block, j) => {
            formData.append(`Translations[${i}].ContentBlocks[${j}].DisplayOrder`, block.displayOrder.toString());
            formData.append(`Translations[${i}].ContentBlocks[${j}].BlockType`, block.blockType.toString());
            if (block.content) {
              formData.append(`Translations[${i}].ContentBlocks[${j}].Content`, block.content);
            }

            // Update -> existingImage and imageToReplace
            formData.append(`Translations[${i}].ContentBlocks[${j}].Id`, block.id.toString());
            if (block.existingImage) {
              formData.append(`Translations[${i}].ContentBlocks[${j}].ExistingImage.Id`, block.existingImage.id.toString());
              formData.append(`Translations[${i}].ContentBlocks[${j}].ExistingImage.url`, block.existingImage.url);
              formData.append(`Translations[${i}].ContentBlocks[${j}].ExistingImage.altText`, block.existingImage.altText?.toString() || '');
              formData.append(`Translations[${i}].ContentBlocks[${j}].ExistingImage.contentType`, block.existingImage.contentType);
              formData.append(`Translations[${i}].ContentBlocks[${j}].ExistingImage.caption`, block.existingImage.caption?.toString() || '');
            }
            if (block.imageToReplace && 'file' in block.imageToReplace) {
              formData.append(`Translations[${i}].ContentBlocks[${j}].ImageToReplace.file`, block.imageToReplace.file);
            }
          });
        }
      });
    }

    return formData;
  }
}
