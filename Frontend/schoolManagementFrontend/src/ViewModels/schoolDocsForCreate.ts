export interface SchoolDocsForCreate {
  documentName: string;
  documentType: string;
  documentFile: File;
}
// Wrapper type for dialog result
export interface DocumentDialogResult {
  document: SchoolDocsForCreate;
  keepOpen?: boolean;
}