export interface WorkProject {
  id: string;
  title: string;
  description: string;
  category: string;
  technique: string;
  materials: string[];
  completionDate: Date;
  client?: string;
  location?: string;
  imageUrl: string;
  galleryImages: string[];
  featured?: boolean;
  dimensions?: string;
  duration?: string; // project duration
}

export interface WorkCategory {
  id: string;
  name: string;
  description: string;
  projectCount: number;
}
