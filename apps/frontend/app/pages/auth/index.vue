<script lang="ts" setup>
	import * as z from "zod";
	import type { FormSubmitEvent, AuthFormField, ButtonProps } from "@nuxt/ui";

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
		{
			name: "remember",
			type: "checkbox",
			label: "Remember me",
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

	function toggleMode() {
		isRegister.value = !isRegister.value;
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
			:submit="{ label: submitLabel, block: true }"
			@submit="onSubmit"
		>
			<template #footer>
				<template v-if="!isRegister">
					<p>
						Aren't a member yet?
						<span
							class="text-primary font-medium cursor-pointer"
							@click="toggleMode"
						>
							Get Started</span
						>
					</p>
				</template>
				<template v-else>
					<p>
						Already a member?
						<span
							class="text-primary font-medium cursor-pointer"
							@click="toggleMode"
						>
							Log in</span
						>
					</p>
					<ULink> </ULink>
				</template>
			</template>
		</UAuthForm>
	</UPageCard>
</template>
