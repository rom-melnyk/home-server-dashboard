export interface CommandResult {
  command: string
  output: string
  error: string
  exitCode: number
  success: boolean
}

export interface StatusResponse {
  serverVersion: string
  timestamp: string
  data: Record<string, CommandResult>
}
