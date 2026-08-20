export interface Quote {
  id: number;
  text: string;
  author?: string;
}

export interface UpsertQuote {
  text: string;
  author?: string;
}
