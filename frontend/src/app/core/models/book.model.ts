export interface Book {
  id: number;
  title: string;
  author: string;
  publishedDate: string; // ISO date string
}

export interface UpsertBook {
  title: string;
  author: string;
  publishedDate: string;
}
