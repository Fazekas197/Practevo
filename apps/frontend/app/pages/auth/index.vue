<script lang="ts" setup>
	import * as z from "zod";
	import type { FormSubmitEvent, AuthFormField, ButtonProps } from "@nuxt/ui";
	import { p } from "#build/ui/prose";

	const supabase = useSupabaseClient();

	definePageMeta({
		layout: "auth",
		middleware: [
			function () {
				// Get the current user state
				const user = useSupabaseUser();

				// If a user exists, redirect them away from the auth page
				if (user.value) {
					return navigateTo("/auth/onboarding"); // Change "/" to your actual logged-in route (e.g., "/dashboard")
				}
			},
		],
	});

	const toast = useToast();

	// Toggle between login and register mode
	const isRegister = ref(false);

	// Social providers
	const providers: ButtonProps[] = [
		{
			label: "Google",
			icon: "i-simple-icons-google",
			variant: "soft",
			onClick: async () => {
				const { error } = await supabase.auth.signInWithOAuth({
					provider: "google",
					options: {
						// Redirect the user to /confirm to process the auth token before redirecting to the app
						redirectTo: `${window.location.origin}/auth/confirm`,
					},
				});

				// Supabase redirects the page on success, so we only need to handle errors
				if (error) {
					toast.add({
						title: "Authentication Failed",
						description: error.message,
					});
				}
			},
		},
		// {
		// 	label: "Facebook",
		// 	icon: "i-simple-icons-facebook",
		// 	variant: "soft",
		// 	onClick: async () => {
		// 		const { error } = await supabase.auth.signInWithOAuth({
		// 			provider: "facebook",
		// 			options: {
		// 				// Redirect the user to /confirm to process the auth token before redirecting to the app
		// 				redirectTo: `${window.location.origin}/auth/confirm`,
		// 			},
		// 		});

		// 		// Supabase redirects the page on success, so we only need to handle errors
		// 		if (error) {
		// 			toast.add({
		// 				title: "Authentication Failed",
		// 				description: error.message,
		// 			});
		// 		}
		// 	},
		// },
	];

	// Login fields
	const loginFields: AuthFormField[] = [
		{
			name: "email",
			type: "email",
			label: "Email",
			placeholder: "Enter your email",
			required: true,
		},
		{
			name: "password",
			type: "password",
			label: "Password",
			placeholder: "Enter your password",
			required: true,
		},
	];

	// Register fields
	const registerFields: AuthFormField[] = [
		{
			name: "email",
			type: "email",
			label: "Email",
			placeholder: "Enter your email",
			required: true,
		},
		{
			name: "password",
			type: "password",
			label: "Password",
			placeholder: "Enter your password",
			required: true,
		},
		{
			name: "confirmPassword",
			type: "password",
			label: "Confirm Password",
			placeholder: "Confirm your password",
			required: true,
		},
	];

	// Computed fields based on mode
	const fields = computed(() =>
		isRegister.value ? registerFields : loginFields,
	);

	// Login schema
	const loginSchema = z.object({
		email: z.email("Invalid email"),
		password: z
			.string({ message: "Password is required" })
			.min(8, "Must be at least 8 characters"),
	});

	// Register schema
	const registerSchema = z
		.object({
			email: z.email("Invalid email"),
			password: z
				.string({ message: "Password is required" })
				.min(8, "Must be at least 8 characters"),
			confirmPassword: z.string({
				message: "Please confirm your password",
			}),
		})
		.refine((data) => data.password === data.confirmPassword, {
			message: "Passwords do not match",
			path: ["confirmPassword"],
		});

	// Computed schema based on mode
	const schema = computed(() =>
		isRegister.value ? registerSchema : loginSchema,
	);

	// Form title and description
	const title = computed(() =>
		isRegister.value ? "Create an account" : "Welcome back",
	);
	const description = computed(() =>
		isRegister.value
			? "Fill in the details to get started."
			: "Enter your credentials to access your account.",
	);

	// Submit button label
	const submitLabel = computed(() =>
		isRegister.value ? "Get Started" : "Log In",
	);

	async function onSubmit(payload: FormSubmitEvent<any>) {
		const { email, password } = payload.data;
		let authError = null;

		if (isRegister.value) {
			const { error } = await supabase.auth.signUp({
				email,
				password,
				options: {
					emailRedirectTo: `${window.location.origin}/auth/confirm`,
				},
			});
			authError = error;
		} else {
			const { error } = await supabase.auth.signInWithPassword({
				email,
				password,
			});
			authError = error;
		}

		if (authError) {
			toast.add({
				title: isRegister.value
					? "Registration Failed"
					: "Login Failed",
				description: authError.message,
			});
		} else {
			toast.add({
				title: isRegister.value ? "Account Created" : "Logged In",
				description: isRegister.value
					? "Check your email for the confirmation link!"
					: "Welcome back!",
			});
			if (!isRegister.value) {
				navigateTo("/");
			}
		}
	}

	// Template ref to access the form's internal state
	const authFormRef = ref<any>(null);

	function toggleMode() {
		isRegister.value = !isRegister.value;
	}

	useSeoMeta({
		title: "Log In or Sign Up | Practevo",
		description:
			"Sign in to your Practevo account or create a new one to start tracking your music practice.",
		robots: "noindex, nofollow",
		ogTitle: "Log In or Sign Up | Practevo",
		ogDescription:
			"Sign in to your Practevo account or create a new one to start tracking your music practice.",
		ogType: "website",
		ogSiteName: "Practevo",
		twitterCard: "summary",
	});

	const isResettingPassword = ref(false);

	async function forgotPassword() {
		// Trigger the form's built-in email validation to show inline errors
		const result = await authFormRef.value?.formRef?.validate({
			name: "email",
			silent: true,
		});

		if (!result) return;

		const email = authFormRef.value?.state?.email?.trim();
		if (!email) return;

		isResettingPassword.value = true;

		const { error } = await supabase.auth.resetPasswordForEmail(email, {
			redirectTo: `${window.location.origin}/auth/reset-password`,
		});

		isResettingPassword.value = false;

		if (error) {
			toast.add({
				title: "Reset Failed",
				description: error.message,
				color: "error",
				icon: "i-lucide-alert-circle",
			});
		} else {
			toast.add({
				title: "Check your email",
				description:
					"We've sent you a password reset link. Please check your inbox.",
				color: "success",
				icon: "i-lucide-mail-check",
			});
		}
	}
</script>

<template>
	<UPageCard class="w-full max-w-md">
		<UAuthForm
			:key="isRegister ? 'register' : 'login'"
			:schema="schema"
			:fields="fields"
			:providers="providers"
			:title="title"
			:description="description"
			:submit="{
				label: submitLabel,
				block: true,
				loading: isResettingPassword,
			}"
			@submit="onSubmit"
			ref="authFormRef"
		>
			<template #footer>
				<template v-if="!isRegister">
					<div
						class="flex flex-col items-center justify-center text-sm text-text-grey mt-2"
					>
						<p>
							Don't have an account?
							<span
								class="text-primary font-medium cursor-pointer hover:underline transition-all"
								@click="toggleMode"
							>
								Sign up</span
							>
						</p>
						<p
							class="text-primary font-medium cursor-pointer hover:underline transition-all"
							@click="forgotPassword"
						>
							Forgot your password?
						</p>
					</div>
				</template>
				<template v-else>
					<div
						class="flex flex-col items-center justify-center gap-3 text-sm text-text-grey mt-2"
					>
						<p>
							Already have an account?
							<span
								class="text-primary font-medium cursor-pointer hover:underline transition-all"
								@click="toggleMode"
							>
								Log in</span
							>
						</p>
					</div>
				</template>
				<p class="text-text-grey mt-3 text-xs">
					By {{ isRegister ? "signing up" : "signing in" }} you agree
					to our
					<NuxtLink
						to="/policy.html"
						target="_blank"
						class="underline"
					>
						Terms of Service
					</NuxtLink>
					and
					<NuxtLink
						to="/policy.html"
						target="_blank"
						class="underline"
					>
						Privacy Policy
					</NuxtLink>
					.
				</p>
			</template>
		</UAuthForm>
	</UPageCard>
</template>
