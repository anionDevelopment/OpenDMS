import { Component, EventEmitter, inject, Input, Output, ChangeDetectionStrategy } from '@angular/core';
import { DocumentDTO, FolderDTO, OpenDMSBackendService } from '../../../generated/open-dms-backend';
import { StorageService } from '../../../services/storage.service';
import { ContentDeletionService } from '../../../services/content-deletion.service';
import { MatDialog } from '@angular/material/dialog';
import { EditContainerDialogComponent } from '../edit-container-dialog/edit-container-dialog.component';
import { ConfirmationDialogComponent } from '../confirmation-dialog/confirmation-dialog.component';
import { DocumentUploadService } from '../../../services/document-upload.service';

@Component({
  selector: 'app-edit-container-menu',
  standalone: false,
  templateUrl: './edit-container-menu.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './edit-container-menu.component.scss'
})
export class EditContainerMenuComponent {
  @Input()
  containerId: string | null | undefined = null;

  @Input()
  containerTitle: string | null | undefined = null;

  @Input()
  userIsAllowedToAddDocument = true;//TODO set initial value to false and set only to true when user has permission to do that

  @Input()
  userIsAllowedToAddFolder = true;//TODO set initial value to false and set only to true when user has permission to do that

  @Output()
  folderAdded: EventEmitter<FolderDTO> = new EventEmitter<FolderDTO>();

  @Output()
  documentAdded: EventEmitter<DocumentDTO> = new EventEmitter<DocumentDTO>();

  @Output()
  containerRemoved: EventEmitter<void> = new EventEmitter<void>();

  @Output()
  containerTitleChanged: EventEmitter<string> = new EventEmitter<string>();

  readonly dialog = inject(MatDialog);
  constructor(private storageService: StorageService, private openDMSBackendService: OpenDMSBackendService, private documentUploadService: DocumentUploadService, private contentDeletionService: ContentDeletionService) {
  }

  addDocument(event: Event): void {
    //the event comes from a file-input, so its target carries the chosen files.
    const file: File = (event.target as HTMLInputElement).files![0];
    this.documentUploadService.uploadDocument(this.containerId!, file).subscribe(newDocument => {
      this.documentAdded.next(newDocument);
    });
  }

  addFolder(): void {
    this.openDMSBackendService.aPIV4OpenDMSBackendAddFolderParentFolderIdNamePost(this.containerId!, "New folder", this.storageService.getAccessToken()).subscribe(newFolderId => {
      this.openDMSBackendService.aPIV4OpenDMSBackendGetFolderIdGet(newFolderId, this.storageService.getAccessToken()).subscribe((newFolder) => {
        this.folderAdded.next(newFolder);
      });
    });
  }

  edit(): void {
    const dialogRef = this.dialog.open(EditContainerDialogComponent, {
      data: { containerTitle: this.containerTitle ?? '' },
    });
    dialogRef.afterClosed().subscribe(result => {
      if (result?.save) {
        const newTitle: string = result.data.containerTitle;
        this.openDMSBackendService.aPIV4OpenDMSBackendRenameContainerIdNewNamePost(this.containerId!, newTitle, this.storageService.getAccessToken()).subscribe(() => {
          this.containerTitleChanged.emit(newTitle);
        });
      }
    });
  }

  removeContainer(): void {
    const dialogRef = this.dialog.open(ConfirmationDialogComponent);
    dialogRef.afterClosed().subscribe(userConfirmedAction => {
      if (userConfirmedAction) {
        this.contentDeletionService.softDelete(this.containerId!)
          .subscribe(() => {
            this.containerRemoved.emit();
          });
      }
    });
  }
}
