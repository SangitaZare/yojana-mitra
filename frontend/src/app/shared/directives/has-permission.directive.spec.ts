import { Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { AuthService } from '../../core/auth/auth.service';
import { HasPermissionDirective } from './has-permission.directive';

@Component({
  imports: [HasPermissionDirective],
  template: `<button *appHasPermission="'Villagers.Delete'">Delete</button>`,
})
class HostComponent {}

describe('HasPermissionDirective', () => {
  const permissions = signal<string[]>([]);

  beforeEach(() => {
    permissions.set([]);
    TestBed.configureTestingModule({
      imports: [HostComponent],
      providers: [{ provide: AuthService, useValue: { hasPermission: (code: string) => permissions().includes(code) } }],
    });
  });

  const render = async () => {
    const fixture = TestBed.createComponent(HostComponent);
    await fixture.whenStable();
    return fixture;
  };

  it('hides the element without the permission', async () => {
    const fixture = await render();
    expect(fixture.nativeElement.querySelector('button')).toBeNull();
  });

  it('shows the element with the permission', async () => {
    permissions.set(['Villagers.Delete']);
    const fixture = await render();
    expect(fixture.nativeElement.querySelector('button')?.textContent).toContain('Delete');
  });

  it('reacts when permissions change (e.g. another user signs in)', async () => {
    const fixture = await render();

    permissions.set(['Villagers.Delete']);
    await fixture.whenStable();
    expect(fixture.nativeElement.querySelector('button')).not.toBeNull();

    permissions.set([]);
    await fixture.whenStable();
    expect(fixture.nativeElement.querySelector('button')).toBeNull();
  });
});
