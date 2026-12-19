// Данные пользователя, которые нужны интерфейсу и сервисам приложения.
export interface IUser {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  role: UserRole;
  createdAt: Date;
  isActive: boolean;
}

// Роли, доступные в демонстрационной модели пользователей.
export enum UserRole {
  Admin = 'Admin',
  User = 'User',
  Manager = 'Manager',
  Guest = 'Guest'
}

// Поля, необходимые для регистрации нового пользователя.
export interface IUserCreateRequest {
  firstName: string;
  lastName: string;
  email: string;
  role: UserRole;
}

// Разрешает частичное обновление профиля при сохранении его id.
export interface IUserUpdateRequest extends Partial<IUserCreateRequest> {
  id: number;
}
