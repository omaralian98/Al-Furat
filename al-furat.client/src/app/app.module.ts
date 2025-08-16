import { HttpClientModule } from '@angular/common/http';
import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { HeaderComponent } from './components/header/header.component';
import { LogoComponent } from './components/logo/logo.component';
import { HomeComponent } from './pages/home/home.component';
import { AboutComponent } from './pages/about/about.component';
import { FooterComponent } from './components/footer/footer.component';
import { ButtonComponent } from './components/button/button.component';
import { NavigationComponent } from './components/navigation/navigation.component';
import { NavigationItemComponent } from './components/navigation-item/navigation-item.component';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { HeroComponent } from './components/hero/hero.component';
import { CtaComponent } from './components/cta/cta.component';
import { AppLocalizationModule } from './app-localization-module';
import { LanguageSwitcherComponent } from './components/language-switcher/language-switcher.component';
import { ContactComponent } from './pages/contact/contact.component';
import { TeamComponent } from './pages/team/team.component';
import { GalleryComponent } from './pages/gallery/gallery.component';
import { WorkComponent } from './pages/work/work.component';
import { BlogComponent } from './pages/blog/blog.component';
import { NotfoundComponent } from './pages/notfound/notfound.component';
import { BannerComponent } from './components/banner/banner.component';
import { CustomSelectComponent } from './components/custom-select/custom-select.component';
import { CustomSelectItemComponent } from './components/custom-select-item/custom-select-item.component';
import { DefaultLayoutComponent } from './layouts/default-layout/default-layout.component';
import { OurTeamComponent } from './components/our-team/our-team.component';
import { OurTeamCardComponent } from './components/our-team-card/our-team-card.component';
import { UnderConstructionComponent } from './pages/under-construction/under-construction.component';
import { GalleryItemComponent } from './components/gallery-item/gallery-item.component';

// Services
import { LanguageService } from './services/language.service';
import { LocalizationService } from './services/localization.service';
import { DataLoadingService } from './services/data-loading.service';
import { TeamMemberService } from './services/team-member.service';
import { WorkProjectService } from './services/work-project.service';
import { BlogPostService } from './services/blog-post.service';
import { ServiceService } from './services/service.service';
import { GalleryService } from './services/gallery.service';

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
    BlogComponent,
    NotfoundComponent,
    BannerComponent,
    CustomSelectComponent,
    CustomSelectItemComponent,
    DefaultLayoutComponent,
    OurTeamComponent,
    OurTeamCardComponent,
    UnderConstructionComponent,
    GalleryItemComponent
  ],
  imports: [
    BrowserModule,
    HttpClientModule,
    AppRoutingModule,
    FontAwesomeModule,
    AppLocalizationModule
  ],
  providers: [
    LanguageService,
    LocalizationService,
    DataLoadingService,
    TeamMemberService,
    WorkProjectService,
    BlogPostService,
    ServiceService,
    GalleryService
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
