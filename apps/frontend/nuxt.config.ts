import { fileURLToPath } from "node:url";

export default defineNuxtConfig({
	compatibilityDate: "2025-07-15",
	future: {
		compatibilityVersion: 4,
	},
	srcDir: "app",
	devtools: { enabled: false },
	app: {
		head: {
			link: [
				{ rel: "icon", type: "image/svg+xml", href: "/favicon.svg" },
				{ rel: "icon", type: "image/x-icon", href: "/favicon.ico" },
				{
					rel: "icon",
					type: "image/png",
					sizes: "32x32",
					href: "/favicon-32x32.png",
				},
				{
					rel: "icon",
					type: "image/png",
					sizes: "16x16",
					href: "/favicon-16x16.png",
				},
				{
					rel: "apple-touch-icon",
					sizes: "180x180",
					href: "/apple-touch-icon.png",
				},
			],
		},
	},
	modules: [
		"@comark/nuxt",
		"@nuxt/ui",
		"@pinia/nuxt",
		"@nuxtjs/supabase",
		"nuxt-echarts",
		"@vite-pwa/nuxt",
		"@vercel/speed-insights",
		"@vercel/analytics",
		"motion-v/nuxt",
	],
	echarts: {
		charts: ["BarChart", "PieChart"],
		components: ["TooltipComponent", "GridComponent", "LegendComponent"],
		renderer: "canvas",
	},
	supabase: {
		redirectOptions: {
			login: "/auth",
			callback: "/auth/confirm",
			exclude: ["/auth", "/auth/*"],
		},
	},
	runtimeConfig: {
		public: {
			apiBase:
				process.env.NUXT_PUBLIC_API_BASE ||
				"http://localhost:5076/api/v1",
		},
	},
	css: ["~/assets/css/main.css"],
	ui: {
		colorMode: false,
	},
	build: {
		transpile: ["@internationalized/date"],
	},
	alias: {
		cookie: "cookie-es",
	},
	nitro: {
		alias: {
			cookie: "cookie-es",
		},
		externals: {
			inline: [
				"vue",
				"vue-router",
				"@vue/runtime-core",
				"@vue/reactivity",
				"@vue/shared",
				"pinia",
			],
		},
	},
	vite: {
		plugins: [
			{
				name: "fix-windows-backslash-imports",
				enforce: "post",
				transform(code: string) {
					// @comark/nuxt injects imports with Windows backslash paths
					// into Vue SFC compiled output. Backslashes like \utils → \u
					// get misinterpreted as Unicode escape sequences by Rollup.
					if (code.includes("'") && code.includes("\\")) {
						const fixed = code.replace(
							/from\s+'([^']*\\[^']*)'/g,
							(_, p: string) => `from '${p.replace(/\\/g, "/")}'`,
						);
						if (fixed !== code) return { code: fixed, map: null };
					}
				},
			},
		],
		optimizeDeps: {
			include: ["vue", "vue-router", "pinia"],
		},
		ssr: {
			noExternal: [
				"vue",
				"vue-router",
				"@vue/runtime-core",
				"@vue/reactivity",
				"@vue/shared",
				"pinia",
			],
		},
	},
	pwa: {
		registerType: "autoUpdate",
		registerWebManifestInRouteRules: true,
		manifest: {
			name: "Practevo",
			short_name: "Practevo",
			start_url: "/",
			description: "Music Study Tracker",
			theme_color: "#121212",
			background_color: "#121212",
			display: "standalone",
			icons: [
				{
					src: "/icon-192.png",
					sizes: "192x192",
					type: "image/png",
				},
				{
					src: "/icon-512.png",
					sizes: "512x512",
					type: "image/png",
				},
				{
					src: "/maskable-icon.png",
					sizes: "512x512",
					type: "image/png",
					purpose: "maskable",
				},
			],
			screenshots: [
				{
					src: "/screenshots/dashboard.png",
					sizes: "1080x2097",
					type: "image/png",
					form_factor: "narrow",
					label: "Dashboard",
				},
				{
					src: "/screenshots/exercise.png",
					sizes: "1080x2097",
					type: "image/png",
					form_factor: "narrow",
					label: "Exercise library",
				},
				{
					src: "/screenshots/plan.png",
					sizes: "1080x2097",
					type: "image/png",
					form_factor: "narrow",
					label: "Training plan",
				},
				{
					src: "/screenshots/session.png",
					sizes: "1080x2097",
					type: "image/png",
					form_factor: "narrow",
					label: "Study session",
				},
				{
					src: "/screenshots/ai.png",
					sizes: "1080x2097",
					type: "image/png",
					form_factor: "narrow",
					label: "AI assistant",
				},
				{
					src: "/screenshots/db.png",
					sizes: "1080x2097",
					type: "image/png",
					form_factor: "narrow",
					label: "Exercise Library",
				},
			],
		},
		client: {
			installPrompt: true,
		},
		workbox: {
			navigateFallback: null,
			globPatterns: ["**/*.{js,css,ico,png,svg,woff,woff2}"],
			runtimeCaching: [
				{
					urlPattern:
						/\.(?:png|jpe?g|svg|gif|webp|avif|ico|woff2?)$/i,
					handler: "CacheFirst",
					options: {
						cacheName: "static-assets",
						expiration: {
							maxEntries: 100,
							maxAgeSeconds: 30 * 24 * 60 * 60,
						},
					},
				},
				{
					urlPattern: /^\/api\/.*/i,
					handler: "NetworkOnly",
				},
				{
					urlPattern: /\.supabase\.co/i,
					handler: "NetworkOnly",
				},
			],
		},
	},
});
