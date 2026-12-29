// Matches LoanDto on the server
export interface Loan {
  loanId: number;
  itemId: number;
  itemName: string;
  memberId: number;
  memberName: string;
  loanDate: string;
  dueDate: string;
  returnDate: string | null;     // null = still open
}

// Matches LoanInputDto on the server
export interface LoanInput {
  itemId: number;
  memberId: number;
  dueDate: string;
}