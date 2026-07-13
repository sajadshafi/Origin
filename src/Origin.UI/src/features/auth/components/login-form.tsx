import { useState } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { Link, useNavigate, useSearchParams } from "react-router-dom";
import { AlertCircle, ArrowRight, Eye, EyeOff, Lock, Mail } from "lucide-react";
import { Button, FormField, Input } from "@/shared/components/ui";
import { ApiError } from "@/shared/api";
import { AUTH_PATHS, DEFAULT_AUTHENTICATED_ROUTE } from "@/shared/lib/routes";
import { useLogin } from "../hooks/use-login";
import { loginSchema, type LoginSchema } from "../validation/auth.schema";

export function LoginForm() {
  const navigate = useNavigate();
  const [searchParams] = useSearchParams();
  const redirect = searchParams.get("redirect") ?? DEFAULT_AUTHENTICATED_ROUTE;
  const [showPassword, setShowPassword] = useState(false);
  const [formError, setFormError] = useState<string | null>(null);

  const {
    register,
    handleSubmit,
    setError,
    formState: { errors },
  } = useForm<LoginSchema>({
    resolver: zodResolver(loginSchema),
      defaultValues: { email: "superadmin@origin.com", password: "SuperAdmin@123" },
  });

  const { mutate: login, isPending } = useLogin();

  const onSubmit = (values: LoginSchema) => {
    setFormError(null);
    login(values, {
      onSuccess: () => navigate(redirect, { replace: true }),
      onError: (error) => {
        if (error instanceof ApiError && error.isValidationError) {
          for (const [field, message] of Object.entries(error.toFieldErrors())) {
            setError(field as keyof LoginSchema, { message });
          }
          return;
        }
        setFormError(error instanceof Error ? error.message : "Unable to sign in.");
      },
    });
  };

  return (
    <div className="space-y-6">
      <div className="space-y-1.5">
        <h2 className="text-2xl font-semibold tracking-tight">Welcome back</h2>
        <p className="text-sm text-muted-foreground">Sign in to your Origin console.</p>
      </div>

      <form onSubmit={handleSubmit(onSubmit)} noValidate className="space-y-4">
        {formError && (
          <div className="flex items-start gap-2 rounded-md border border-destructive/30 bg-destructive/10 px-3 py-2.5 text-sm text-destructive">
            <AlertCircle className="mt-0.5 size-4 shrink-0" />
            {formError}
          </div>
        )}

        <FormField label="Email" htmlFor="email" error={errors.email?.message} required>
          <div className="relative">
            <Mail className="pointer-events-none absolute left-3 top-1/2 size-4 -translate-y-1/2 text-muted-foreground" />
            <Input
              id="email"
              type="email"
              autoComplete="email"
              placeholder="you@company.com"
              className="pl-9"
              aria-invalid={!!errors.email}
              disabled={isPending}
              {...register("email")}
            />
          </div>
        </FormField>

        <FormField label="Password" htmlFor="password" error={errors.password?.message} required>
          <div className="relative">
            <Lock className="pointer-events-none absolute left-3 top-1/2 size-4 -translate-y-1/2 text-muted-foreground" />
            <Input
              id="password"
              type={showPassword ? "text" : "password"}
              autoComplete="current-password"
              placeholder="••••••••"
              className="px-9"
              aria-invalid={!!errors.password}
              disabled={isPending}
              {...register("password")}
            />
            <button
              type="button"
              onClick={() => setShowPassword((v) => !v)}
              className="absolute right-3 top-1/2 -translate-y-1/2 text-muted-foreground hover:text-foreground"
              tabIndex={-1}
              aria-label={showPassword ? "Hide password" : "Show password"}
            >
              {showPassword ? <EyeOff className="size-4" /> : <Eye className="size-4" />}
            </button>
          </div>
        </FormField>

        <div className="flex justify-end">
          <Link
            to={AUTH_PATHS.FORGOT_PASSWORD}
            className="text-sm text-primary hover:underline"
          >
            Forgot password?
          </Link>
        </div>

        <Button type="submit" className="w-full" isLoading={isPending}>
          {!isPending && <ArrowRight />}
          Sign in
        </Button>
      </form>

      <p className="rounded-md bg-muted px-3 py-2 text-center text-xs text-muted-foreground">
        Demo credentials are pre-filled. Mock backend runs entirely in your browser.
      </p>
    </div>
  );
}
