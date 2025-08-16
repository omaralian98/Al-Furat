export interface BaseEntity {
  id: number;
  createdAt: Date;
  updatedAt?: Date;
  isDeleted: boolean;
  isActive: boolean;
} 