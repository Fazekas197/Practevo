export type AgentType = "Teacher" | "ExerciseGenerator";

export interface MessageDto {
	id: number;
	message: string;
	role: "user" | "assistant";
	agentType: AgentType | null;
	createdAt: string;
}

export interface SessionDto {
	id: number;
	title: string;
	createdAt: string;
	messages: MessageDto[];
}

export interface ChatRequest {
	sessionId: number;
	message: string;
	agentType?: AgentType | null;
}

export interface ChatResponse {
	sessionId: number;
	response: string;
	agentType: AgentType;
}

export interface CreateSessionResponse {
	sessionId: number;
}

export interface QuotaResponse {
	messagesRemaining: number;
	tokensRemaining: number;
	windowResetUtc: string;
}
