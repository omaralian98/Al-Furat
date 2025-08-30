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

// Dashboard Components
import { LoginComponent } from './pages/login/login.component';
import { DashboardLayoutComponent } from './layouts/dashboard-layout/dashboard-layout.component';
import { DashboardComponent } from './pages/dashboard/dashboard.component';
import { DashboardWorkProjectsComponent } from './pages/dashboard/work-projects/dashboard-work-projects.component';
import { DashboardGalleryComponent as DashboardGalleryComponent } from './pages/dashboard/gallery/dashboard-gallery.component';
import { DashboardBlogComponent as DashboardBlogComponent } from './pages/dashboard/blog/dashboard-blog.component';
import { DashboardTeamComponent as DashboardTeamComponent } from './pages/dashboard/team/dashboard-team.component';

// Guards
import { AuthGuard } from './guards/auth.guard';
import {BlogViewComponent} from './pages/blog-view/blog-view.component';
import {DashboardUsersComponent} from './pages/dashboard/users/dashboard-users.component';
import {DashboardCompanyProfileComponent} from './pages/dashboard/company-profile/dashboard-company-profile.component';

const routes: Routes =
  [
    // Public routes
    {
      path: '',
      children: [
        { path: '', component: HomeComponent },
        { path: 'about', component: AboutComponent },
        { path: 'contact', component: ContactComponent },
        { path: 'gallery', component: GalleryComponent },
        { path: 'work', component: WorkComponent },
        { path: 'work/:id', component: WorkViewComponent },
        { path: 'blog', component: BlogComponent },
        { path: 'blog/:id', component: BlogViewComponent }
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

    { path: 'login', component: LoginComponent },
    // Dashboard routes
    {
      path: 'dashboard',
      children: [
        { path: '', component: DashboardComponent },
        { path: 'work-projects', component: DashboardWorkProjectsComponent },
        { path: 'gallery', component: DashboardGalleryComponent },
        { path: 'blogs', component: DashboardBlogComponent },
        { path: 'team', component: DashboardTeamComponent },
        { path: 'users', component: DashboardUsersComponent },
        { path: 'profile', component: DashboardCompanyProfileComponent }
      ],
      component: DashboardLayoutComponent,
      canActivate: [AuthGuard]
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
