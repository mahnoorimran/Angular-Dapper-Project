
import { CanDeactivateFn } from '@angular/router';

export interface CanComponentDeactivate {
  canDeactivate: () => boolean;
}

export const CanDeactivateGuard: CanDeactivateFn<CanComponentDeactivate> = (component) => {
  if (component.canDeactivate()) {
    return true; 
  } else {
    return confirm('Are you sure you want to leave this page? Unsaved changes will be lost.');
  }
};
