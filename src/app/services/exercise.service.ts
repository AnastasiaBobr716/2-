import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IExercise, IExerciseCreateRequest, IExerciseUpdateRequest } from '../models/exercise.model';
import { IApiResponse, IPaginatedResponse } from '../models/api-response.model';
import { BaseApiService } from './base-api.service';

@Injectable({
  providedIn: 'root'
})
// Демонстрационная реализация CRUD для упражнений без подключения к серверу.
export class ExerciseService extends BaseApiService {
  // Начальные записи позволяют сразу увидеть заполненный список тренировок.
  private mockExercises: IExercise[] = [
    {
      id: 1,
      name: 'Отжимания',
      description: 'Классические отжимания от пола',
      sets: 3,
      reps: 15,
      isCompleted: true,
      completedAt: new Date('2026-10-08T10:30:00')
    },
    {
      id: 2,
      name: 'Приседания',
      description: 'Приседания со штангой',
      sets: 4,
      reps: 12,
      weight: 60,
      isCompleted: true,
      completedAt: new Date('2026-10-08T10:45:00')
    },
    {
      id: 3,
      name: 'Планка',
      description: 'Статическое упражнение на кор',
      sets: 3,
      reps: 1,
      duration: 60,
      isCompleted: true,
      completedAt: new Date('2026-10-08T11:00:00')
    },
    {
      id: 4,
      name: 'Подтягивания',
      description: 'Подтягивания на турнике',
      sets: 3,
      reps: 10,
      isCompleted: false
    }
  ];

  // Следующий id назначается при создании новой записи.
  private nextId = 5;

  // Возвращает список упражнений в формате ответа с пагинацией.
  getExercisesAsync(): Observable<IApiResponse<IPaginatedResponse<IExercise>>> {
    const response: IPaginatedResponse<IExercise> = {
      items: [...this.mockExercises],
      totalCount: this.mockExercises.length,
      page: 1,
      pageSize: 50
    };
    return this.simulateNetworkDelay(this.createSuccessResponse(response, 'Упражнения загружены'));
  }

  // Ищет упражнение по id и сообщает NOT_FOUND, если его нет в списке.
  getExerciseByIdAsync(id: number): Observable<IApiResponse<IExercise>> {
    const exercise = this.mockExercises.find(e => e.id === id);
    if (!exercise) {
      return this.simulateError<IApiResponse<IExercise>>(
        this.createErrorResponse('NOT_FOUND', `Упражнение с ID ${id} не найдено`)
      );
    }
    return this.simulateNetworkDelay(this.createSuccessResponse(exercise, 'Упражнение найдено'));
  }

  // Создаёт незавершённое упражнение и добавляет его в локальный список.
  createExerciseAsync(request: IExerciseCreateRequest): Observable<IApiResponse<IExercise>> {
    const newExercise: IExercise = {
      id: this.nextId++,
      ...request,
      isCompleted: false
    };
    this.mockExercises.push(newExercise);
    return this.simulateNetworkDelay(this.createSuccessResponse(newExercise, 'Упражнение создано'));
  }

  // Заменяет переданные поля найденного упражнения, сохраняя остальные.
  updateExerciseAsync(request: IExerciseUpdateRequest): Observable<IApiResponse<IExercise>> {
    const index = this.mockExercises.findIndex(e => e.id === request.id);
    if (index === -1) {
      return this.simulateError<IApiResponse<IExercise>>(
        this.createErrorResponse('NOT_FOUND', `Упражнение с ID ${request.id} не найдено`)
      );
    }
    this.mockExercises[index] = { ...this.mockExercises[index], ...request };
    return this.simulateNetworkDelay(this.createSuccessResponse(this.mockExercises[index], 'Упражнение обновлено'));
  }

  // Удаляет запись по индексу после проверки существования.
  deleteExerciseAsync(id: number): Observable<IApiResponse<boolean>> {
    const index = this.mockExercises.findIndex(e => e.id === id);
    if (index === -1) {
      return this.simulateError<IApiResponse<boolean>>(
        this.createErrorResponse('NOT_FOUND', `Упражнение с ID ${id} не найдено`)
      );
    }
    this.mockExercises.splice(index, 1);
    return this.simulateNetworkDelay(this.createSuccessResponse(true, 'Упражнение удалено'));
  }

  // Переключает статус выполнения и обновляет время завершения.
  toggleExerciseCompleteAsync(id: number): Observable<IApiResponse<IExercise>> {
    const index = this.mockExercises.findIndex(e => e.id === id);
    if (index === -1) {
      return this.simulateError<IApiResponse<IExercise>>(
        this.createErrorResponse('NOT_FOUND', `Упражнение с ID ${id} не найдено`)
      );
    }
    const exercise = this.mockExercises[index];
    exercise.isCompleted = !exercise.isCompleted;
    exercise.completedAt = exercise.isCompleted ? new Date() : undefined;
    return this.simulateNetworkDelay(this.createSuccessResponse(exercise, 'Статус обновлён'));
  }
}
