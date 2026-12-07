import { SchoolDocsForCreate } from "./schoolDocsForCreate";

export interface AddSchoolViewModel {
  schoolName: string;
  addressLine1: string;
  addressLine2: string;
  city: string;
  state: string;
  postalCode: string;
  country: string;
  phoneNumber: string;
  faxNumber: string;
  alternatePhoneNumber: string;
  email: string;
  schoolType: string;
  schoolNumber: string;
  registrationNumber: string;
  educationBoard: string;
  schoolLogo: File;
  schoolCategory: string;
  establishedDate: Date;
  gstNumber: string;
  panNumber: string;
  schoolDocuments: SchoolDocsForCreate[];
}