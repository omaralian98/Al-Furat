export interface Message {
  id: number;
  messageContent: string;
  name?: string;
  email?: string;
  isRead: boolean;
}

export interface SendMessage {
  messageContent: string;
  name?: string;
  email?: string;
}
