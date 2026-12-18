import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ProfileViewModel } from '../../viewmodels/profile.viewmodel';

@Component({
  selector: 'app-profile-view',
  standalone: true,
  imports: [CommonModule],
  providers: [ProfileViewModel],
  template: `
    <div class="profile-container">
      <div class="spinner-overlay" *ngIf="viewModel.isLoading$ | async">
        <div class="spinner"></div>
        <span class="loading-text">Загрузка профиля...</span>
      </div>

      <div class="error-banner" *ngIf="viewModel.error$ | async as error">
        {{ error }}
      </div>

      <ng-container *ngIf="(viewModel.user$ | async) as user">
        <div class="card profile-card">
          <div class="profile-header">
            <div class="avatar">{{ viewModel.initials }}</div>
            <div class="profile-info">
              <h1 class="profile-name">{{ viewModel.fullName }}</h1>
              <span class="badge" [class.badge-active]="user.isActive" [class.badge-inactive]="!user.isActive">
                {{ user.isActive ? 'Активный профиль' : 'Неактивный профиль' }}
              </span>
            </div>
          </div>
        </div>

        <div class="card personal-data-card">
          <h2 class="card-title">Личные данные</h2>
          <div class="data-list">
            <div class="data-item">
              <span class="data-label">Имя</span>
              <span class="data-value">{{ viewModel.fullName }}</span>
            </div>
            <div class="data-item">
              <span class="data-label">Email</span>
              <span class="data-value">{{ user.email }}</span>
            </div>
            <div class="data-item">
              <span class="data-label">Роль</span>
              <span class="data-value">{{ user.role }}</span>
            </div>
          </div>
        </div>

        <div class="card progress-card">
          <h2 class="card-title">Общий прогресс</h2>
          <div class="progress-section">
            <div class="progress-header">
              <span class="progress-value">82/100</span>
            </div>
            <div class="progress-bar">
              <div class="progress-fill" style="width: 82%"></div>
            </div>
            <p class="progress-caption">Отличный темп</p>
          </div>
        </div>
      </ng-container>
    </div>
  `,
  styles: [`
    .profile-container {
      padding: 32px;
      max-width: 800px;
    }

    .spinner-overlay {
      position: fixed;
      inset: 0;
      background: rgba(255, 255, 255, 0.75);
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      gap: 16px;
      z-index: 1000;
    }

    .spinner {
      width: 40px;
      height: 40px;
      border: 4px solid #e2e8f0;
      border-top-color: #3B82F6;
      border-radius: 50%;
      animation: spin 0.8s linear infinite;
    }

    @keyframes spin {
      to { transform: rotate(360deg); }
    }

    .loading-text {
      font-size: 14px;
      color: #64748b;
    }

    .error-banner {
      background: #fef2f2;
      border: 1px solid #fecaca;
      color: #b91c1c;
      border-radius: 12px;
      padding: 12px 16px;
      margin-bottom: 24px;
      font-size: 14px;
    }

    .card {
      background: #ffffff;
      border-radius: 16px;
      padding: 24px;
      box-shadow: 0 1px 3px rgba(0, 0, 0, 0.08);
      border: 1px solid #e2e8f0;
      margin-bottom: 24px;
    }

    .card-title {
      font-size: 18px;
      font-weight: 600;
      color: #1e293b;
      margin: 0 0 16px 0;
    }

    .profile-header {
      display: flex;
      align-items: center;
      gap: 20px;
    }

    .avatar {
      width: 80px;
      height: 80px;
      border-radius: 50%;
      background: #3B82F6;
      color: #ffffff;
      display: flex;
      align-items: center;
      justify-content: center;
      font-size: 28px;
      font-weight: 700;
    }

    .profile-info {
      display: flex;
      flex-direction: column;
      gap: 8px;
    }

    .profile-name {
      font-size: 24px;
      font-weight: 700;
      color: #1e293b;
      margin: 0;
    }

    .badge {
      display: inline-flex;
      align-items: center;
      padding: 4px 12px;
      border-radius: 20px;
      font-size: 12px;
      font-weight: 600;
      width: fit-content;
    }

    .badge-active {
      background: #dcfce7;
      color: #166534;
    }

    .badge-inactive {
      background: #fee2e2;
      color: #991b1b;
    }

    .data-list {
      display: flex;
      flex-direction: column;
      gap: 16px;
    }

    .data-item {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 12px 0;
      border-bottom: 1px solid #f1f5f9;
    }

    .data-item:last-child {
      border-bottom: none;
    }

    .data-label {
      font-size: 14px;
      color: #64748b;
    }

    .data-value {
      font-size: 14px;
      font-weight: 500;
      color: #1e293b;
    }

    .progress-section {
      display: flex;
      flex-direction: column;
      gap: 12px;
    }

    .progress-header {
      display: flex;
      justify-content: flex-end;
    }

    .progress-value {
      font-size: 24px;
      font-weight: 700;
      color: #3B82F6;
    }

    .progress-bar {
      height: 12px;
      background: #e2e8f0;
      border-radius: 6px;
      overflow: hidden;
    }

    .progress-fill {
      height: 100%;
      background: #3B82F6;
      border-radius: 6px;
      transition: width 0.3s ease;
    }

    .progress-caption {
      font-size: 14px;
      color: #64748b;
      margin: 0;
      text-align: center;
    }

    @media (max-width: 768px) {
      .profile-container {
        padding: 16px;
      }
    }
  `]
})
export class ProfileViewComponent implements OnInit {
  constructor(public viewModel: ProfileViewModel) {}

  ngOnInit(): void {
    this.viewModel.loadProfileAsync();
  }
}
