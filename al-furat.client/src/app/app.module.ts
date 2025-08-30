import {HTTP_INTERCEPTORS, HttpClientModule} from '@angular/common/http';
import {NgModule} from '@angular/core';
import {BrowserModule} from '@angular/platform-browser';
import {FormsModule, ReactiveFormsModule} from '@angular/forms';
import {NgxMasonryModule} from 'ngx-masonry';

import {AppRoutingModule} from './app-routing.module';
import {AppComponent} from './app.component';
import {HeaderComponent} from './components/header/header.component';
import {LogoComponent} from './components/logo/logo.component';
import {HomeComponent} from './pages/home/home.component';
import {AboutComponent} from './pages/about/about.component';
import {FooterComponent} from './components/footer/footer.component';
import {ButtonComponent} from './components/button/button.component';
import {NavigationComponent} from './components/navigation/navigation.component';
import {NavigationItemComponent} from './components/navigation-item/navigation-item.component';
import {FontAwesomeModule} from '@fortawesome/angular-fontawesome';
import {HeroComponent} from './components/hero/hero.component';
import {CtaComponent} from './components/cta/cta.component';
import {AppLocalizationModule} from './app-localization-module';
import {LanguageSwitcherComponent} from './components/language-switcher/language-switcher.component';
import {ContactComponent} from './pages/contact/contact.component';
import {TeamComponent} from './pages/team/team.component';
import {GalleryComponent} from './pages/gallery/gallery.component';
import {WorkComponent} from './pages/work/work.component';
import {WorkViewComponent} from './pages/work-view/work-view.component';
import {BlogComponent} from './pages/blog/blog.component';
import {NotfoundComponent} from './pages/notfound/notfound.component';
import {BannerComponent} from './components/banner/banner.component';
import {CustomSelectComponent} from './components/custom-select/custom-select.component';
import {CustomSelectItemComponent} from './components/custom-select-item/custom-select-item.component';
import {DefaultLayoutComponent} from './layouts/default-layout/default-layout.component';
import {OurTeamComponent} from './components/our-team/our-team.component';
import {OurTeamCardComponent} from './components/our-team-card/our-team-card.component';
import {UnderConstructionComponent} from './pages/under-construction/under-construction.component';
import {GalleryItemComponent} from './components/gallery-item/gallery-item.component';

// Dashboard Components
import {LoginComponent} from './pages/login/login.component';
import {DashboardLayoutComponent} from './layouts/dashboard-layout/dashboard-layout.component';
import {DashboardComponent} from './pages/dashboard/dashboard.component';
import {DashboardWorkProjectsComponent} from './pages/dashboard/work-projects/dashboard-work-projects.component';
import {DashboardGalleryComponent } from './pages/dashboard/gallery/dashboard-gallery.component';
import {DashboardBlogComponent } from './pages/dashboard/blog/dashboard-blog.component';
import {DashboardTeamComponent } from './pages/dashboard/team/dashboard-team.component';

// Services
import {
  LanguageService,
  TeamMemberService,
  WorkProjectService,
  BlogPostService,
  GalleryService,
  AuthService,
  ToastService,
  DashboardService,
  CompanyProfileService
} from './services';
import {SafeUrlPipe} from './pages/work-view/safe-url.pipe';
import {ToastComponent} from './components/toast/toast.component';
import {provideAnimations} from '@angular/platform-browser/animations';
import {NgOptimizedImage} from "@angular/common";
import {InfiniteScrollDirective} from "ngx-infinite-scroll";
import { BlogViewComponent } from './pages/blog-view/blog-view.component';
import {AuthInterceptor} from './interceptors/auth.interceptor';
import { DashboardUsersComponent } from './pages/dashboard/users/dashboard-users.component';
import { DashboardCompanyProfileComponent } from './pages/dashboard/company-profile/dashboard-company-profile.component';


@NgModule({
  declarations: [
    AppComponent,
    HeaderComponent,
    LogoComponent,
    HomeComponent,
    AboutComponent,
    FooterComponent,
    ButtonComponent,
    NavigationComponent,
    NavigationItemComponent,
    HeroComponent,
    CtaComponent,
    LanguageSwitcherComponent,
    ContactComponent,
    TeamComponent,
    GalleryComponent,
    WorkComponent,
    WorkViewComponent,
    BlogComponent,
    NotfoundComponent,
    BannerComponent,
    CustomSelectComponent,
    CustomSelectItemComponent,
    DefaultLayoutComponent,
    OurTeamComponent,
    OurTeamCardComponent,
    UnderConstructionComponent,
    GalleryItemComponent,
    // Dashboard Components
    LoginComponent,
    DashboardLayoutComponent,
    DashboardComponent,
    DashboardWorkProjectsComponent,
    DashboardGalleryComponent,
    DashboardBlogComponent,
    DashboardTeamComponent,
    ToastComponent,
    BlogViewComponent,
    DashboardUsersComponent,
    DashboardCompanyProfileComponent
  ],
    imports: [
        BrowserModule,
        HttpClientModule,
        FormsModule,
        ReactiveFormsModule,
        AppRoutingModule,
        FontAwesomeModule,
        AppLocalizationModule,
        NgxMasonryModule,
        SafeUrlPipe,
        NgOptimizedImage,
        InfiniteScrollDirective
    ],
  providers: [
    LanguageService,
    TeamMemberService,
    WorkProjectService,
    BlogPostService,
    GalleryService,
    AuthService,
    ToastService,
    DashboardService,
    CompanyProfileService,
    provideAnimations(),
    { provide: HTTP_INTERCEPTORS, useClass: AuthInterceptor, multi: true }
  ],
  bootstrap: [AppComponent]
})
export class AppModule {
}
