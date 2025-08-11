import { Component, OnInit } from '@angular/core';
import { WorkProject, WorkCategory } from '../../models/WorkProject';

@Component({
  selector: 'app-work',
  standalone: false,
  templateUrl: './work.component.html',
  styleUrl: './work.component.css'
})
export class WorkComponent implements OnInit {
  projects: WorkProject[] = [];
  categories: WorkCategory[] = [];
  featuredProjects: WorkProject[] = [];
  selectedCategory: string = 'all';

  ngOnInit(): void {
    this.loadCategories();
    this.loadProjects();
    this.loadFeaturedProjects();
  }

  private loadCategories(): void {
    this.categories = [
      {
        id: 'all',
        name: 'All Work',
        description: 'All our craftsmanship projects',
        projectCount: 15
      },
      {
        id: 'mosaic',
        name: 'Mosaic Art',
        description: 'Intricate mosaic patterns and designs',
        projectCount: 6
      },
      {
        id: 'inlay',
        name: 'Mother-of-Pearl Inlay',
        description: 'Furniture and decorative pieces with mother-of-pearl inlay',
        projectCount: 5
      },
      {
        id: 'furniture',
        name: 'Custom Furniture',
        description: 'Handcrafted furniture pieces',
        projectCount: 4
      }
    ];
  }

  private loadProjects(): void {
    this.projects = [
      {
        id: '1',
        title: 'Damascus Palace Restoration',
        description: 'Complete restoration of traditional mosaic work in a historic Damascus palace, featuring geometric patterns and calligraphy.',
        category: 'mosaic',
        technique: 'Traditional Damascus Mosaic',
        materials: ['Marble', 'Mother-of-Pearl', 'Ebony Wood', 'Gold Leaf'],
        completionDate: new Date('2024-10-15'),
        client: 'Syrian Ministry of Culture',
        location: 'Damascus, Syria',
        imageUrl: '../../../assets/images/work/damascus-palace.jpg',
        galleryImages: [
          '../../../assets/images/work/damascus-palace-1.jpg',
          '../../../assets/images/work/damascus-palace-2.jpg',
          '../../../assets/images/work/damascus-palace-3.jpg'
        ],
        featured: true,
        dimensions: '50m² total area',
        duration: '8 months'
      },
      {
        id: '2',
        title: 'Luxury Hotel Reception Desk',
        description: 'Stunning reception desk featuring intricate mother-of-pearl inlay work with traditional Syrian patterns.',
        category: 'inlay',
        technique: 'Mother-of-Pearl Inlay',
        materials: ['Walnut Wood', 'Mother-of-Pearl', 'Silver Wire'],
        completionDate: new Date('2024-09-20'),
        client: 'Four Seasons Hotel',
        location: 'Beirut, Lebanon',
        imageUrl: '../../../assets/images/work/hotel-reception.jpg',
        galleryImages: [
          '../../../assets/images/work/hotel-reception-1.jpg',
          '../../../assets/images/work/hotel-reception-2.jpg'
        ],
        featured: true,
        dimensions: '4m x 2m x 1.2m',
        duration: '3 months'
      },
      {
        id: '3',
        title: 'Private Villa Dining Set',
        description: 'Complete dining room set with table and chairs featuring traditional Eastern woodwork and mother-of-pearl details.',
        category: 'furniture',
        technique: 'Wood Carving & Inlay',
        materials: ['Oak Wood', 'Mother-of-Pearl', 'Brass Accents'],
        completionDate: new Date('2024-08-10'),
        client: 'Private Collector',
        location: 'Dubai, UAE',
        imageUrl: '../../../assets/images/work/dining-set.jpg',
        galleryImages: [
          '../../../assets/images/work/dining-set-1.jpg',
          '../../../assets/images/work/dining-set-2.jpg',
          '../../../assets/images/work/dining-set-3.jpg'
        ],
        dimensions: 'Table: 3m x 1.5m, 8 Chairs',
        duration: '4 months'
      },
      {
        id: '4',
        title: 'Mosque Mihrab Decoration',
        description: 'Sacred geometric mosaic patterns for mosque mihrab, incorporating traditional Islamic calligraphy and star patterns.',
        category: 'mosaic',
        technique: 'Islamic Geometric Mosaic',
        materials: ['Marble', 'Lapis Lazuli', 'Gold Leaf', 'Ceramic'],
        completionDate: new Date('2024-07-05'),
        client: 'Al-Noor Mosque Foundation',
        location: 'Amman, Jordan',
        imageUrl: '../../../assets/images/work/mosque-mihrab.jpg',
        galleryImages: [
          '../../../assets/images/work/mosque-mihrab-1.jpg',
          '../../../assets/images/work/mosque-mihrab-2.jpg'
        ],
        featured: true,
        dimensions: '6m x 4m',
        duration: '6 months'
      },
      {
        id: '5',
        title: 'Executive Office Desk',
        description: 'Handcrafted executive desk with secret compartments and intricate mother-of-pearl geometric patterns.',
        category: 'furniture',
        technique: 'Traditional Joinery & Inlay',
        materials: ['Mahogany', 'Mother-of-Pearl', 'Brass Hardware'],
        completionDate: new Date('2024-06-15'),
        client: 'Business Executive',
        location: 'London, UK',
        imageUrl: '../../../assets/images/work/executive-desk.jpg',
        galleryImages: [
          '../../../assets/images/work/executive-desk-1.jpg',
          '../../../assets/images/work/executive-desk-2.jpg'
        ],
        dimensions: '2m x 1m x 0.8m',
        duration: '2 months'
      },
      {
        id: '6',
        title: 'Cultural Center Wall Installation',
        description: 'Large-scale mosaic wall installation depicting the history of Eastern craftsmanship through various periods.',
        category: 'mosaic',
        technique: 'Contemporary Mosaic Art',
        materials: ['Various Stones', 'Glass', 'Metal Accents'],
        completionDate: new Date('2024-05-20'),
        client: 'Cultural Heritage Foundation',
        location: 'Istanbul, Turkey',
        imageUrl: '../../../assets/images/work/cultural-center.jpg',
        galleryImages: [
          '../../../assets/images/work/cultural-center-1.jpg',
          '../../../assets/images/work/cultural-center-2.jpg',
          '../../../assets/images/work/cultural-center-3.jpg'
        ],
        dimensions: '15m x 3m',
        duration: '5 months'
      }
    ];
  }

  private loadFeaturedProjects(): void {
    this.featuredProjects = this.projects.filter(project => project.featured);
  }

  filterByCategory(categoryId: string): void {
    this.selectedCategory = categoryId;
  }

  get filteredProjects(): WorkProject[] {
    if (this.selectedCategory === 'all') {
      return this.projects;
    }
    return this.projects.filter(project => project.category === this.selectedCategory);
  }

  formatDate(date: Date): string {
    return date.toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'long'
    });
  }
}
