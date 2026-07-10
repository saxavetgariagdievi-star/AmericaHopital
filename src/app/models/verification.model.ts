export interface SendVerificationCodeDto
{
    email: string;
}

export interface VerifyCodeDto
{
    email: string;
    code: string;
}

export interface SendVerificationResponseDto
{
    email: string;
    code: string;
}