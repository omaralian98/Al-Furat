import { NgModule } from '@angular/core';
import { ExtraOptions, RouterModule, Routes } from '@angular/router';
import { HomeComponent } from './pages/home/home.component';
import { AboutComponent } from './pages/about/about.component';
import { GalleryComponent } from './pages/gallery/gallery.component';
import { ContactComponent } from './pages/contact/contact.component';
import { WorkComponent } from './pages/work/work.component';
import { BlogComponent } from './pages/blog/blog.component';
import { NotfoundComponent } from './pages/notfound/notfound.component';
import { WorkViewComponent } from './pages/work-view/work-view.component';
import { TeamComponent } from './pages/team/team.component';
import { DefaultLayoutComponent } from './layouts/default-layout/default-layout.component';
import { UnderConstructionComponent } from './pages/under-construction/under-construction.component';

const routes: Routes =
  [
    {
      path: '',
      children: [
        { path: '', component: HomeComponent },
        { path: 'about', component: AboutComponent },
        { path: 'contact', component: ContactComponent },
        { path: 'gallery', component: GalleryComponent },
        { path: 'work', component: WorkComponent },
        { path: 'work/:id', component: WorkViewComponent },
        { path: 'blog', component: BlogComponent }
      ],
      component: DefaultLayoutComponent
    },
    {
      path: '',
      children: [
        { path: 'team', component: TeamComponent }
      ],
      component: UnderConstructionComponent
    },
    { path: '**', component: NotfoundComponent }
  ];


const routerOptions: ExtraOptions = {
  enableTracing: true,
  scrollPositionRestoration: 'enabled',
  anchorScrolling: 'enabled',
  scrollOffset: [0, 64],
};

@NgModule({
  imports: [RouterModule.forRoot(routes, routerOptions)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
