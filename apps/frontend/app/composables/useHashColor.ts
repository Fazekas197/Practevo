/**
 * Generates a deterministic HSL color from any string input.
 *
 * Uses a simple hash function (djb2) to convert the string into a
 * numeric value, then maps it to an HSL hue. Saturation and lightness
 * are fixed for readability against a dark background.
 *
 * @param label - The string to generate a color for (e.g., "Violin", "Percussion")
 * @returns An object with `bg` and `text` CSS color strings.
 *          `bg` has 50% opacity, `text` has full opacity.
 */
export function useHashColor(label: string) {
	const hash = djb2(label.toLowerCase());

	// Map the hash to a hue (0–360)
	const hue = ((hash % 360) + 360) % 360;

	// Fixed saturation and lightness tuned for readability on dark backgrounds
	const saturation = 65;
	const lightness = 60;

	const bg = `hsla(${hue}, ${saturation}%, ${lightness}%, 0.2)`;
	const text = `hsl(${hue}, ${saturation}%, ${lightness}%)`;

	return { bg, text };
}

/**
 * djb2 hash function — fast, simple, and produces a good distribution
 * of values for short strings like instrument names.
 */
function djb2(str: string): number {
	let hash = 5381;
	for (let i = 0; i < str.length; i++) {
		hash = (hash * 33) ^ str.charCodeAt(i);
	}
	return hash >>> 0; // Force unsigned 32-bit integer
}
