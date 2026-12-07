import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SchoolDocumentModalComponent } from './school-document-modal-component';

describe('SchoolDocumentModalComponent', () => {
  let component: SchoolDocumentModalComponent;
  let fixture: ComponentFixture<SchoolDocumentModalComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SchoolDocumentModalComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SchoolDocumentModalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
