import { TestBed } from '@angular/core/testing';
import { firstValueFrom, of } from 'rxjs';

import { ContainerOption, ContainerOptionsService } from './container-options.service';
import { FolderDTO, OpenDMSBackendService } from '../generated/open-dms-backend';
import { StorageService } from './storage.service';

describe('ContainerOptionsService', () => {
  let service: ContainerOptionsService;
  const folders: Record<string, FolderDTO> = {
    folder1: { id: 'folder1', name: 'Invoices', containedFolderIds: ['folder2'] },
    folder2: { id: 'folder2', name: '2026', containedFolderIds: [] },
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        {
          provide: OpenDMSBackendService,
          useValue: {
            aPIV4OpenDMSBackendGetAllViewableStorageLocationsGet: () => of([
              { id: 'location2', name: 'Private', containedFolderIds: [] },
              { id: 'location1', name: 'Company', containedFolderIds: ['folder1'] },
            ]),
            aPIV4OpenDMSBackendGetFolderIdGet: (folderId: string) => of(folders[folderId]),
          }
        },
        {
          provide: StorageService,
          useValue: {
            getAccessToken: () => 'accesstoken1',
          }
        },
      ]
    });
    service = TestBed.inject(ContainerOptionsService);
  });

  it('should return every storage-location and every folder below it with its path, sorted by path', async () => {
    // act
    const containerOptions: ContainerOption[] = await firstValueFrom(service.getContainerOptions());

    // assert
    expect(containerOptions).toEqual([
      { id: 'location1', path: ['Company'] },
      { id: 'folder1', path: ['Company', 'Invoices'] },
      { id: 'folder2', path: ['Company', 'Invoices', '2026'] },
      { id: 'location2', path: ['Private'] },
    ]);
  });
});
