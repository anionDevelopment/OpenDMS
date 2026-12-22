import { Component, EventEmitter, Input, OnInit, Output, ViewChild, ChangeDetectionStrategy, AfterViewInit, inject } from '@angular/core';
import { DocumentPreviewDTO } from '../../../generated/open-dms-backend';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { UserPreferencesService } from '../../../services/user-preferences.service';
import { TimeFormat, defaultTimeFormat } from '../timestamp/time-format';
import { Observable, map } from 'rxjs';

@Component({
  selector: 'app-document-table',
  standalone: false,
  templateUrl: './document-table.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './document-table.component.scss'
})
export class DocumentTableComponent implements OnInit, AfterViewInit {
  /** The format in which the user wants timestamps to be shown. */
  readonly timeFormat$: Observable<TimeFormat> = inject(UserPreferencesService).getPreferences().pipe(map(preferences => preferences.timeFormat ?? defaultTimeFormat));

  displayedColumns: string[] = ["id", "preview", "name", "importdate", "lasteditdate", "options"];

  @Input()
  documents$: Observable<DocumentPreviewDTO[]> | null = null;
  dataSource = new MatTableDataSource<DocumentPreviewDTO>([]);

  @Output()
  documentRemoved: EventEmitter<string> = new EventEmitter<string>();

  @ViewChild(MatSort) sort!: MatSort;

  ngOnInit(): void {
    if (this.documents$) {
      this.documents$.subscribe(newDocumentList => {
        this.dataSource.data = newDocumentList;
      });
    }
  }

  ngAfterViewInit(): void {
    this.dataSource.sort = this.sort;
    this.dataSource.sortingDataAccessor = (item, property) => {
      switch (property) {
        case 'id': return item.readableId ?? '';
        case 'name': return item.title ?? '';
        case 'importdate': return item.importDate ?? '';
        case 'lasteditdate': return item.versionTimestamp ?? '';
        default: return '';
      }
    };
  }

  onDocumentRemoved(documentId: string) {
    this.dataSource.data = this.dataSource.data.filter(item => item.id != documentId);
    this.documentRemoved.emit(documentId);
  }

}
