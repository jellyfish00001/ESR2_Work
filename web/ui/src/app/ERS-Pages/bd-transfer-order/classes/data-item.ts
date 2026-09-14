export interface BdTransferOrder {
  id: string;
  rno: string;
  status: string;
  stepname: string;
  emplid: string;
  name: string;
  termination_dt: Date | null;
  company: string;
  signUser: string;
  signStatus: string;
}

export interface checkFormResult {
  emplid: string;
  id: string;
}
