export interface GalleryItem {
  order?: number,
  src: string,
  columnsCount?: number,
  rowsCount?: number,
  text?: string,
  subItems?: GalleryItem[],
}
