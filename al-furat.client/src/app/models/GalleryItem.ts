export interface GalleryItem {
  order?: number,
  src: string,
  width?: string,
  height?: string,
  text?: string,
  subItems?: GalleryItem[],
}
