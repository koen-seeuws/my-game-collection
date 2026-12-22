// Hands the pictures chosen in a file input to .NET one by one, made smaller first.

/** Opens the browser's file picker (or the camera, for an input with "capture"). */
export function open(input) {
    input.click();
}

/** The files chosen in the input. The input is emptied, so the same file can be chosen again. */
export function takeFiles(input) {
    const files = [...input.files];
    input.value = "";
    return {
        names: () => files.map(file => file.name),
        shrink: (index, maxSize) => shrink(files[index], maxSize)
    };
}

/**
 * Redraws a picture at most maxSize pixels wide and high. That also turns it upright, converts what only this browser
 * can read (e.g. an iPhone's HEIC), and leaves out what the camera wrote in the file, like where it was taken.
 * Fails when the browser cannot read the file as a picture.
 */
async function shrink(file, maxSize) {
    const url = URL.createObjectURL(file);
    try {
        const image = new Image();
        image.src = url;
        await image.decode();

        const scale = Math.min(1, maxSize / Math.max(image.naturalWidth, image.naturalHeight));
        const canvas = document.createElement("canvas");
        canvas.width = Math.max(1, Math.round(image.naturalWidth * scale));
        canvas.height = Math.max(1, Math.round(image.naturalHeight * scale));
        canvas.getContext("2d").drawImage(image, 0, 0, canvas.width, canvas.height);

        // PNGs may be see-through, which JPEG can't be.
        const type = file.type === "image/png" ? "image/png" : "image/jpeg";
        const blob = await new Promise(resolve => canvas.toBlob(resolve, type, 0.85));
        if (!blob)
            throw new Error(`${file.name} could not be converted.`);
        return blob;
    } finally {
        URL.revokeObjectURL(url);
    }
}
