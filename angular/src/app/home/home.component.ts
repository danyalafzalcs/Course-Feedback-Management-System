import { Component, Injector, ChangeDetectionStrategy, OnInit } from '@angular/core';
import { AppComponentBase } from '@shared/app-component-base';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import { LocalizePipe } from '@shared/pipes/localize.pipe';
@Component({
  templateUrl: './home.component.html',
  animations: [appModuleAnimation()],
  changeDetection: ChangeDetectionStrategy.OnPush,
  standalone: true,
  imports: [LocalizePipe],
})
export class HomeComponent extends AppComponentBase implements OnInit {

  

  constructor(
    injector: Injector,
  
  ) {
    super(injector);
  }

  ngOnInit(): void {
    
    
  }

}
