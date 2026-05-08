import { HttpInterceptorFn, HttpResponse } from '@angular/common/http';
import { tap } from 'rxjs/operators';
import { environment } from '@environments/environment';

export const loggingInterceptor: HttpInterceptorFn = (req, next) => {
  if (environment.logLevel === 'debug' || environment.logLevel === 'info') {
    console.log('HTTP Request:', req.method, req.url);
  }

  const startTime = Date.now();

  return next(req).pipe(
    tap((event) => {
      if (event instanceof HttpResponse) {
        const elapsedTime = Date.now() - startTime;
        
        if (environment.logLevel === 'debug' || environment.logLevel === 'info') {
          console.log('HTTP Response:', req.method, req.url, event.status, `${elapsedTime}ms`);
        }
      }
    })
  );
}
