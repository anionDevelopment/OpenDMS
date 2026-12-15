import { NgxCultureSelectorComponent } from '@aniondev/ngx-culture-selector';
import { ProfilePictureComponent } from './profile-picture/profile-picture.component';
import { NgxDarkmodeToggleButtonComponent } from '@aniondev/ngx-darkmode-toggle-button';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TimestampComponent } from './timestamp/timestamp.component';
import { UserDashboardComponent } from './user-dashboard/user-dashboard.component';
import { UserSettingsComponent } from './user-settings/user-settings.component';
import { UserSettingComponent } from './user-setting/user-setting.component';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatButtonModule } from '@angular/material/button';
import { MatTabsModule } from '@angular/material/tabs';
import { UserAreaContainerComponent } from './user-area-container/user-area-container.component';
import { MatDividerModule } from '@angular/material/divider';
import { HomePageModule } from '../home-page/home-page.module';
import { MatIconModule } from '@angular/material/icon';
import { UserIconComponent } from './user-icon/user-icon.component';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatMenuModule } from '@angular/material/menu';
import { MatTableModule } from '@angular/material/table';
import { MatDialogModule } from '@angular/material/dialog';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatSelectModule } from '@angular/material/select';
import { DocumentsListComponent } from './documents-list/documents-list.component';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatTreeModule } from '@angular/material/tree';
import { DocumentTableComponent } from './document-table/document-table.component';
import { ContentTreeComponent } from './content-tree/content-tree.component';
import { MatExpansionModule } from '@angular/material/expansion';
import { EditContainerMenuComponent } from './edit-container-menu/edit-container-menu.component';
import { ContentViewComponent } from './content-view/content-view.component';
import { SearchComponent } from './search/search.component';
import { EditDocumentDialogComponent } from './edit-document-dialog/edit-document-dialog.component';
import { ViewDocumentComponent } from './view-document/view-document.component';
import { EditContainerDialogComponent } from './edit-container-dialog/edit-container-dialog.component';
import { ConfirmationDialogComponent } from './confirmation-dialog/confirmation-dialog.component';
import { LinkToDocumentComponent } from './link-to-document/link-to-document.component';
import { DocumentPreviewComponent } from './document-preview/document-preview.component';
import { EditDocumentMenuComponent } from './edit-document-menu/edit-document-menu.component';
import { MatGridListModule } from '@angular/material/grid-list';
import { MatSortModule } from '@angular/material/sort';
import { EditStorageLocationMenuComponent } from './edit-storage-location-menu/edit-storage-location-menu.component';
import { MetadataFieldsComponent } from './metadata-fields/metadata-fields.component';
import { DocumentMetadataComponent } from './document-metadata/document-metadata.component';
import { DocumentTagsComponent } from './document-tags/document-tags.component';
import { DocumentRetentionComponent } from './document-retention/document-retention.component';
import { TagManagementComponent } from './tag-management/tag-management.component';
import { AccessTokensComponent } from './access-tokens/access-tokens.component';
import { UserDisplayNameComponent } from './user-display-name/user-display-name.component';

@NgModule({
  declarations: [
    TimestampComponent,
    ConfirmationDialogComponent,
    ContentTreeComponent,
    ContentViewComponent,
    DocumentTableComponent,
    DocumentsListComponent,
    DocumentMetadataComponent,
    DocumentPreviewComponent,
    DocumentRetentionComponent,
    DocumentTagsComponent,
    EditDocumentMenuComponent,
    EditDocumentDialogComponent,
    EditContainerMenuComponent,
    EditContainerDialogComponent,
    EditStorageLocationMenuComponent,
    MetadataFieldsComponent,
    LinkToDocumentComponent,
    UserIconComponent,
    ProfilePictureComponent,
    UserAreaContainerComponent,
    UserDashboardComponent,
    UserDisplayNameComponent,
    UserSettingComponent,
    UserSettingsComponent,
    AccessTokensComponent,
    SearchComponent,
    TagManagementComponent,
    ViewDocumentComponent,
  ],
  exports: [
    //the admin-area uses the tag-management to manage the global tags.
    TagManagementComponent,
    //the admin-area shows users as well, and a user is shown the same way everywhere.
    UserDisplayNameComponent,
  ],
  imports: [
    CommonModule,
    NgxDarkmodeToggleButtonComponent,
    NgxCultureSelectorComponent,
    ReactiveFormsModule,
    FormsModule,
    MatExpansionModule,
    MatFormFieldModule,
    MatDividerModule,
    MatCheckboxModule,
    MatGridListModule,
    MatSortModule,
    MatSelectModule,
    MatMenuModule,
    MatPaginatorModule,
    MatTreeModule,
    MatTooltipModule,
    MatInputModule,
    MatDialogModule,
    MatIconModule,
    MatTableModule,
    MatSidenavModule,
    MatButtonModule,
    MatTabsModule,
    HomePageModule
  ]
})
export class UserAreaModule { }
