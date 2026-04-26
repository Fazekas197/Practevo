<script lang="ts" setup>
	import * as z from "zod";
	import type { FormSubmitEvent, AuthFormField, ButtonProps } from "@nuxt/ui";

	definePageMeta({
		layout: "auth",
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
			onClick: () => {
				toast.add({
					title: "Google",
					description: "Login with Google",
				});
			},
		},
		{
			label: "Facebook",
			icon: "i-simple-icons-facebook",
			variant: "soft",
			onClick: () => {
				toast.add({
					title: "Facebook",
					description: "Login with Facebook",
				});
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

	function onSubmit(payload: FormSubmitEvent<any>) {
		console.log("Submitted", payload.data);
		toast.add({
			title: isRegister.value ? "Account Created" : "Logged In",
			description: `Welcome, ${payload.data.email}!`,
		});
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
