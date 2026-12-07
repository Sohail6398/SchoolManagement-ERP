import { UserViewModel } from "./userViewModel";

export interface LoginResponse {
    accessToken: string;
    refreshToken: string;
    schoolId: string; // Mapped cleanly from C# Guid system to string
    schoolName: string;
    role: string;
    permissions: string[]; // List<string> translates directly to a string array
    user: UserViewModel;
}