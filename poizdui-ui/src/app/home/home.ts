import { Component, OnInit, inject } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../auth/auth.service';
import { TrainApiService } from '../shared/services/train-api.service';
import { HeroComponent } from './components/hero/hero';
import { PopularRoutesComponent } from './components/popular-routes/popular-routes';
import { MobileAppComponent } from './components/mobile-app/mobile-app';
import { FaqComponent } from './components/faq/faq';
import { PopularRoute, FaqItem, SearchQuery } from '../shared/models/route.model';

@Component({
  selector: 'app-home',
  templateUrl: './home.html',
  styleUrl: './home.scss',
  imports: [HeroComponent, PopularRoutesComponent, MobileAppComponent, FaqComponent],
})
export class HomeComponent implements OnInit {
  auth = inject(AuthService);
  private router = inject(Router);
  private trainApi = inject(TrainApiService);

  popularRoutes: PopularRoute[] = [];

  faqItems: FaqItem[] = [
    {
      q: 'Як отримати електронний квиток?',
      a: 'Після оплати квиток надсилається на вашу електронну пошту та зберігається у додатку. Ви можете відкрити QR-код безпосередньо з телефону.',
    },
    {
      q: 'Що робить AI-помічник?',
      a: 'AI-помічник допомагає знайти найзручніші рейси, враховуючи ваші уподобання, та надає персональні рекомендації на основі ваших попередніх подорожей.',
    },
    {
      q: 'На яких мобільних операційних системах працює додаток?',
      a: 'Додаток доступний для Android (APK) та iOS. Ви можете завантажити APK-файл безпосередньо з нашого сайту або знайти додаток в магазині застосунків.',
    },
  ];

  ngOnInit(): void {
    this.trainApi.getPopularRoutes().subscribe({
      next: routes => (this.popularRoutes = routes),
      error: () => {},
    });
  }

  onSearch(query: SearchQuery): void {
    this.router.navigate(['/search-results'], {
      queryParams: { from: query.from, to: query.to, date: query.date },
    });
  }

  onRouteSelected(route: PopularRoute): void {
    this.router.navigate(['/search-results'], {
      queryParams: { from: route.from, to: route.to, date: new Date().toISOString().slice(0, 10) },
    });
  }
}
