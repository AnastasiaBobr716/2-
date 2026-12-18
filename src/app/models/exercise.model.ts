// Упражнение, отображаемое в плане тренировок.
export interface IExercise {
  // Уникальный идентификатор упражнения.
  id: number;
  // Краткое название упражнения.
  name: string;
  // Пояснение или инструкция к выполнению.
  description: string;
  // Число подходов.
  sets: number;
  // Число повторений в подходе.
  reps: number;
  // Дополнительный вес; не нужен для упражнений без отягощения.
  weight?: number;
  // Длительность упражнения, например для планки.
  duration?: number;
  // Отмечено ли упражнение как выполненное.
  isCompleted: boolean;
  // Дата и время выполнения; отсутствует до завершения.
  completedAt?: Date;
}

// Поля, которые пользователь вводит при создании упражнения.
export interface IExerciseCreateRequest {
  name: string;
  description: string;
  sets: number;
  reps: number;
  weight?: number;
  duration?: number;
}

// При обновлении можно передать только изменённые поля, но идентификатор обязателен.
export interface IExerciseUpdateRequest extends Partial<IExerciseCreateRequest> {
  id: number;
}
