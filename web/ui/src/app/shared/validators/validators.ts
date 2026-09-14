import { FormGroup, ValidationErrors, ValidatorFn } from '@angular/forms';
import lodashIsEmpty from 'lodash-es/isEmpty';

/**
 * lodash isEmpty 對 number／boolean 恒為 true（無 enumerable 屬性），不可用來判斷有無填寫
 */
function isControlValueFilled(value: unknown): boolean {
  if (value === null || value === undefined) {
    return false;
  }
  if (typeof value === 'number') {
    return !Number.isNaN(value);
  }
  if (typeof value === 'boolean') {
    return true;
  }
  return !lodashIsEmpty(value);
}

/**
 * 用在檢查 FormGroup：若有填寫一格，則全部都要填寫
 */
export function formAtLeastRequiredCheckValidator(): ValidatorFn {
  return (form: FormGroup): ValidationErrors | null => {
    const controlKeys = Object.keys(form.controls);
    const filledKeys = controlKeys.filter((each) => isControlValueFilled(form.get(each)?.value));

    if (filledKeys.length === 0) {
      return null;
    }

    if (filledKeys.length !== controlKeys.length) {
      return { requiredError: true };
    }

    return null;
  };
}
