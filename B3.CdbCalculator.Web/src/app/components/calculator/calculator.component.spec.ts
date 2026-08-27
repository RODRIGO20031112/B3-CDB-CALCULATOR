import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CalculatorComponent } from './calculator.component';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';

describe('CalculatorComponent', () => {
  let component: CalculatorComponent;
  let fixture: ComponentFixture<CalculatorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CalculatorComponent],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(CalculatorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('deve criar o componente', () => {
    expect(component).toBeTruthy();
  });

  it('deve iniciar com o formulário inválido', () => {
    expect(component.cdbForm.valid).toBeFalsy();
  });

  it('deve validar o valor inicial como obrigatório e positivo', () => {
    const initialValueControl = component.cdbForm.controls['initialValue'];

    initialValueControl.setValue('');
    expect(initialValueControl.valid).toBeFalsy();

    initialValueControl.setValue(-10);
    expect(initialValueControl.valid).toBeFalsy();

    initialValueControl.setValue(1000);
    expect(initialValueControl.valid).toBeTruthy();
  });

  it('deve validar o prazo em meses como maior que 1', () => {
    const monthsControl = component.cdbForm.controls['months'];

    monthsControl.setValue(1);
    expect(monthsControl.valid).toBeFalsy();

    monthsControl.setValue(12);
    expect(monthsControl.valid).toBeTruthy();
  });
});
