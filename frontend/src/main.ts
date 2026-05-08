import { bootstrapApplication } from '@angular/platform-browser';
import { provideRouter } from '@angular/router';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideAnimations } from '@angular/platform-browser/animations';
import { provideStore } from '@ngrx/store';
import { provideEffects } from '@ngrx/effects';
import { provideStoreDevtools } from '@ngrx/store-devtools';

import { AppComponent } from './app/app.component';
import { appRoutes } from './app/app.routing';
import { environment } from './environments/environment';
import { appReducers } from './app/state/app.reducer';
import { authInterceptor } from './app/core/interceptors/auth.interceptor';
import { errorInterceptor } from './app/core/interceptors/error.interceptor';
import { loggingInterceptor } from './app/core/interceptors/logging.interceptor';
import { AuthEffects } from './app/state/auth/auth.effects';

bootstrapApplication(AppComponent, {
  providers: [
    provideRouter(appRoutes),
    provideHttpClient(
      withInterceptors([authInterceptor, errorInterceptor, loggingInterceptor])
    ),
    provideAnimations(),
    provideStore(appReducers),
    provideEffects([AuthEffects]),
    ...(environment.production
      ? []
      : [provideStoreDevtools({ maxAge: 25, logOnly: environment.production })])
  ]
}).catch(err => console.error(err));
