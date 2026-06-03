import { Component, OnInit, inject} from '@angular/core';
import { AuthService } from '../auth/auth.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router'; 
import { ModeratorService } from './moderator.service';

@Component({
  selector: 'app-moderator',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './moderator.html',
  styleUrl: './moderator.scss',
})
export class ModeratorComponent implements OnInit {

  trainTypeTranslation: { [key: string]: string } = {
    'Intercity': 'Інтерсіті',
    'NightExpress': 'Нічний Експрес',
    'Flagship': 'Фірмовий (Флагман)',
    'Regular': 'Звичайний пасажирський'
  };

  carTypeTranslation: { [key: string]: string } = {
    'Coupe': 'Купе',
    'Platzkart': 'Плацкарт',
    'Lux': 'Люкс',
    'Seating': 'Сидячий'
  };
  
  activeTab: string = 'trains';
  private authService = inject(AuthService);

  trains: any[] = [];
  trainForm = { code: '', type: 'Intercity' }; 
  carriageForm = { number: 1, type: 'Coupe', totalSeats: 36 };
  activeTrainIdForCarriage: string | null = null;

  expandedTrainId: string | null = null; 
  isTrainEditMode = false;
  selectedTrainId: string | null = null;
  isCarriageEditMode = false;
  selectedCarriageId: string | null = null;

  routes: any[] = [];
  stations: any[] = [];
  isRouteEditMode = false;
  selectedRouteId: string | null = null;
  routeForm = { originStationId: '', destinationStationId: '', basePrice: 100 };

  reviews: any[] = [];
  reviewFilters = { sortBy: 'date_desc', routeFilter: '', ratingFilter: null as number | null };

  topPositiveTrains: any[] = [];
  topNegativeTrains: any[] = [];

  constructor(
    private moderatorService: ModeratorService,
    private router: Router
  ) {}
  
  ngOnInit(): void {
    this.loadAllData();
  }

  loadTrains(): void {
    this.moderatorService.getTrains().subscribe({
      next: (data: any[]) => this.trains = data,
      error: (err: any) => console.error('Помилка завантаження поїздів', err)
    });
  }

  onSaveTrain(): void {
    if (!this.trainForm.code || !this.trainForm.code.trim()) {
      alert('Будь ласка, введіть коректний код поїзда (наприклад, 074О або ІНТ-722).');
      return;
    }

    if (this.isTrainEditMode && this.selectedTrainId) {
      this.moderatorService.updateTrain(this.selectedTrainId, this.trainForm).subscribe({
        next: (updatedTrain) => {
          this.trains = this.trains.map(t => 
            t.id === (updatedTrain.id || this.selectedTrainId) ? updatedTrain : t
          );
          this.resetTrainForm();
          this.loadTrains(); 
        },
        error: (err) => {
          console.error('Помилка при редагуванні поїзда:', err);
          alert('Помилка при редагуванні поїзда.');
        }
      });
    } else {
      this.moderatorService.createTrain(this.trainForm).subscribe({
        next: (newTrain) => {
          this.trains.push(newTrain); 
          this.resetTrainForm();
          this.loadTrains(); 
        },
        error: (err) => {
          const serverErrors = err?.error?.errors;
          if (Array.isArray(serverErrors)) {
            alert(serverErrors.join('\n'));
          } else {
            alert('Помилка при створенні поїзда.');
          }
        }
      });
    }
  }

  onEditTrain(train: any): void {
    this.isTrainEditMode = true;
    this.selectedTrainId = train.id;
    this.trainForm = {
      code: train.code || train.Code || '', 
      type: train.type || train.Type || 'Intercity'  
    };
  }

  resetTrainForm(): void {
    this.isTrainEditMode = false;
    this.selectedTrainId = null;
    this.trainForm = { code: '', type: 'Intercity' }; 
  }

  onDeleteTrain(train: any): void {
    const trainCode = train.code || train.Code || 'Невідомий';
    
    if (confirm(`Ви справді хочете списати поїзд [ ${trainCode} ] з балансу системи разом із усіма його вагонами?`)) {
      this.moderatorService.deleteTrain(train.id).subscribe({
        next: () => {
          this.loadTrains(); 
        },
        error: (err) => {
          const serverErrors = err?.error?.errors;
          if (Array.isArray(serverErrors)) {
            alert(serverErrors.join('\n')); 
          } else {
            alert(`Помилка при видаленні поїзда [ ${trainCode} ]. Можливо, він задіяний у розкладі рухів.`);
          }
        }
      });
    }
  }

  onPrepareCarriage(train: any): void {
    this.moderatorService.getCarriagesCount(train.id).subscribe({
      next: (count: number) => {
        this.activeTrainIdForCarriage = train.id;
        this.isCarriageEditMode = false;

        this.carriageForm = {
          number: count + 1,
          type: 'Coupe',
          totalSeats: 36
        };
      },
      error: (err) => {
        console.error('Помилка при отриманні кількості вагонів:', err);
        alert('Не вдалося автоматично визначити номер вагона.');
      }
    });
  }
  
  toggleTrainWagons(trainId: string): void {
    this.expandedTrainId = this.expandedTrainId === trainId ? null : trainId;
  }

  onEditCarriage(trainId: string, carriage: any): void {
    this.isCarriageEditMode = true;
    this.activeTrainIdForCarriage = trainId;
    this.selectedCarriageId = carriage.id;
    
    this.carriageForm = {
      number: carriage.number, 
      type: carriage.type || 'Coupe',     
      totalSeats: carriage.totalSeats || 36
    };
  }

  onSaveCarriage(): void {
    if (!this.carriageForm.totalSeats || this.carriageForm.totalSeats <= 0) {
      alert('Кількість місць у вагоні повинна бути більшою за 0!');
      return;
    }
    
    if (this.carriageForm.totalSeats > 150) {
      alert('Занадто велика кількість місць для одного вагона (макс. 150).');
      return;
    }
    
    if (this.isCarriageEditMode && this.selectedCarriageId) {
      this.moderatorService.updateCarriage(this.selectedCarriageId, this.carriageForm).subscribe({
        next: () => {
          this.closeCarriageModal();
          this.loadTrains(); 
        },
        error: (err) => alert('Помилка при редагуванні вагона')
      });
    } else {
      if (!this.activeTrainIdForCarriage) return;
      this.moderatorService.createCarriage(this.activeTrainIdForCarriage, this.carriageForm).subscribe({
        next: (res: any) => {
          this.closeCarriageModal();
          this.loadTrains();
        },
        error: (err: any) => alert('Помилка додавання вагона')
      });
    }
  }

  onDeleteCarriage(train: any, car: any): void {
    const trainCode = train.code || train.Code || 'Невідомий';
    const carriageNumber = car.number || car.Number || '?';
    const carriageId = car.id || car.Id;

    if (confirm(`Ви справді хочете відчепити вагон №${carriageNumber} від поїзда [ ${trainCode} ]?`)) {
      this.moderatorService.deleteCarriage(carriageId).subscribe({
        next: () => {
          this.loadTrains();
        },
        error: (err) => console.error('Помилка видалення вагона:', err)
      });
    }
  }

  closeCarriageModal(): void {
    this.activeTrainIdForCarriage = null;
    this.isCarriageEditMode = false;
    this.selectedCarriageId = null;
    this.carriageForm = { number: 1, type: 'Coupe', totalSeats: 36 };
  }

  loadRoutes(): void {
    this.moderatorService.getRoutes().subscribe({
      next: (data: any[]) => this.routes = data,
      error: (err: any) => console.error('Помилка завантаження маршрутів', err)
    });
  }

  onSaveRoute(): void {
    if (!this.routeForm.originStationId || !this.routeForm.destinationStationId) {
      alert('Будь ласка, оберіть станцію відправлення та прибуття!');
      return;
    }

    if (this.routeForm.originStationId === this.routeForm.destinationStationId) {
      alert('Помилка: Станція відправлення та станція прибуття не можуть бути однаковими!');
      return;
    }

    const isDuplicate = this.routes.some(route => {
      const currentOrigin = route.originStationId || route.OriginStationId;
      const currentDest = route.destinationStationId || route.DestinationStationId;
      
      const isSelf = this.isRouteEditMode && (route.id === this.selectedRouteId || route.Id === this.selectedRouteId);

      return !isSelf && 
             currentOrigin === this.routeForm.originStationId && 
             currentDest === this.routeForm.destinationStationId;
    });

    if (isDuplicate) {
      alert('Такий залізничний маршрут уже прокладений у системі! Дублювання неможливе.');
      return;
    }

    if (this.isRouteEditMode && this.selectedRouteId) {
      this.moderatorService.updateRoute(this.selectedRouteId, this.routeForm).subscribe({
        next: () => {
          this.resetRouteForm();
          this.loadRoutes();
        },
        error: (err) => alert(err?.error?.errors?.[0] || 'Помилка при оновленні маршруту.')
      });
    } else {
      this.moderatorService.createRoute(this.routeForm).subscribe({
        next: () => {
          this.resetRouteForm();
          this.loadRoutes();
        },
        error: (err) => alert(err?.error?.errors?.[0] || 'Помилка при створенні маршруту.')
      });
    }
  }

  onEditRoute(route: any): void {
    this.isRouteEditMode = true;
    this.selectedRouteId = route.id;
    this.routeForm = {
      originStationId: route.originStationId || '',
      destinationStationId: route.destinationStationId || '',
      basePrice: route.basePrice
    };
  }

  onDeleteRoute(id: string): void {
    const routeToDelete = this.routes.find(r => (r.id || r.Id) === id);
    
    let confirmationText = 'Ви справді хочете видалити цей залізничний маршрут?';
    if (routeToDelete) {
      const from = routeToDelete.originCity || routeToDelete.OriginCity || 'Невідомо';
      const to = routeToDelete.destinationCity || routeToDelete.DestinationCity || 'Невідомо';
      confirmationText = `Ви справді хочете видалити маршрут [ ${from} — ${to} ]?`;
    }

    if (confirm(confirmationText)) {
      this.moderatorService.deleteRoute(id).subscribe({
        next: () => {
          this.loadRoutes(); 
        },
        error: (err) => {
          const serverErrors = err?.error?.errors;
          if (Array.isArray(serverErrors)) {
            alert(serverErrors.join('\n'));
          } else {
            alert('Не вдалося видалити маршрут. Можливо, за ним закріплені поїзди в розкладі.');
          }
        }
      });
    }
  }

  resetRouteForm(): void {
    this.isRouteEditMode = false;
    this.selectedRouteId = null;
    this.routeForm = { originStationId: '', destinationStationId: '', basePrice: 100 };
  }

  loadStations(): void {
    this.moderatorService.getStations().subscribe({
      next: (data: any[]) => {
        this.stations = data;
      },
      error: (err: any) => console.error('Помилка завантаження станцій', err)
    });
  }

  loadReviews(): void {
    this.moderatorService.getReviewsForModeration(this.reviewFilters).subscribe({
      next: (data: any[]) => this.reviews = data,
      error: (err: any) => console.error('Помилка завантаження відгуків', err)
    });
  }

  onDeleteReview(rev: any): void {
    const userEmail = rev.userEmail || rev.UserEmail || 'Анонім';
    const reviewId = rev.id || rev.Id;

    if (confirm(`Ви справді хочете видалити відгук пасажира [ ${userEmail} ] через порушення правил?`)) {
      this.moderatorService.deleteReview(reviewId).subscribe({
        next: () => {
          this.loadReviews();
        },
        error: (err) => console.error('Помилка при видаленні відгуку:', err)
      });
    }
  }

  loadAnalytics(): void {
    this.moderatorService.getTopPositiveTrains().subscribe({
      next: (data: any[]) => this.topPositiveTrains = data,
      error: (err: any) => console.error('Помилка аналітики (top-positive):', err)
    });

    this.moderatorService.getTopNegativeTrains().subscribe({
      next: (data: any[]) => this.topNegativeTrains = data,
      error: (err: any) => console.error('Помилка аналітики (top-negative):', err)
    });
  }

  onLogout(): void {
    this.authService.logout();
  }

  loadAllData(): void {
    this.loadTrains();
    this.loadRoutes();
    this.loadReviews();
    this.loadAnalytics();
    this.loadStations();
  }
}
