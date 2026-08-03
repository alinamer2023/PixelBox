/**
 * PixelBox - High Performance HTML5 2D Canvas Engine
 * Handled via Blazor JS Interop
 */
window.PixelBoxCanvas = {
    canvases: {},
    images: {},

    init: function (canvasId) {
        const canvas = document.getElementById(canvasId);
        if (!canvas) return false;
        const ctx = canvas.getContext('2d', { willReadFrequently: true });
        this.canvases[canvasId] = { canvas: canvas, ctx: ctx };
        return true;
    },

    loadImage: function (canvasId, dataUrl) {
        return new Promise((resolve) => {
            if (!dataUrl) return resolve(false);
            const img = new Image();
            img.onload = () => {
                this.images[canvasId] = img;
                this.render(canvasId, {
                    x: 0,
                    y: 0,
                    width: img.naturalWidth,
                    height: img.naturalHeight,
                    rotationDegrees: 0,
                    opacity: 100,
                    flipHorizontal: false,
                    flipVertical: false
                }, {
                    brightness: 0,
                    contrast: 0,
                    saturation: 0,
                    exposure: 0,
                    hueRotate: 0,
                    blur: 0,
                    invert: 0,
                    activeFilter: 0
                }, 1.0);
                resolve(true);
            };
            img.onerror = () => resolve(false);
            img.src = dataUrl;
        });
    },

    render: function (canvasId, transform, color, zoom) {
        const instance = this.canvases[canvasId];
        const img = this.images[canvasId];
        if (!instance || !img) return;

        const { canvas, ctx } = instance;
        zoom = zoom || 1.0;

        // Container sizing
        const parent = canvas.parentElement;
        if (parent) {
            canvas.width = parent.clientWidth || 800;
            canvas.height = parent.clientHeight || 600;
        }

        ctx.save();
        ctx.clearRect(0, 0, canvas.width, canvas.height);

        // Center origin offset
        const centerX = canvas.width / 2;
        const centerY = canvas.height / 2;

        ctx.translate(centerX, centerY);
        ctx.scale(zoom, zoom);

        // Rotation
        if (transform && transform.rotationDegrees) {
            ctx.rotate((transform.rotationDegrees * Math.PI) / 180);
        }

        // Flips
        const scaleX = transform && transform.flipHorizontal ? -1 : 1;
        const scaleY = transform && transform.flipVertical ? -1 : 1;
        ctx.scale(scaleX, scaleY);

        // Color & Filter processing matrix
        let filterString = '';
        if (color) {
            if (color.brightness !== 0) filterString += `brightness(${100 + color.brightness}%) `;
            if (color.contrast !== 0) filterString += `contrast(${100 + color.contrast}%) `;
            if (color.saturation !== 0) filterString += `saturate(${100 + color.saturation}%) `;
            if (color.exposure !== 0) filterString += `brightness(${100 + color.exposure}%) `;
            if (color.hueRotate !== 0) filterString += `hue-rotate(${color.hueRotate}deg) `;
            if (color.blur !== 0) filterString += `blur(${color.blur}px) `;
            if (color.invert !== 0) filterString += `invert(${color.invert}%) `;

            // Preset Filter Maps
            switch (color.activeFilter) {
                case 1: // AutoEnhance
                    filterString += 'contrast(115%) saturate(110%) brightness(105%) ';
                    break;
                case 2: // Grayscale
                    filterString += 'grayscale(100%) ';
                    break;
                case 3: // Sepia
                    filterString += 'sepia(100%) ';
                    break;
                case 4: // Vintage
                    filterString += 'sepia(50%) contrast(120%) saturate(85%) ';
                    break;
                case 5: // Cool
                    filterString += 'hue-rotate(180deg) saturate(110%) ';
                    break;
                case 6: // Warm
                    filterString += 'sepia(30%) saturate(130%) ';
                    break;
                case 7: // HighContrast
                    filterString += 'contrast(160%) ';
                    break;
            }
        }

        ctx.filter = filterString.trim() || 'none';
        ctx.globalAlpha = transform && transform.opacity !== undefined ? transform.opacity / 100 : 1.0;

        const drawWidth = (transform && transform.width) ? transform.width : img.naturalWidth;
        const drawHeight = (transform && transform.height) ? transform.height : img.naturalHeight;

        // Draw centered
        ctx.drawImage(img, -drawWidth / 2, -drawHeight / 2, drawWidth, drawHeight);

        ctx.restore();
    },

    applyCrop: function (canvasId, cropX, cropY, cropW, cropH) {
        return new Promise((resolve) => {
            const img = this.images[canvasId];
            if (!img) return resolve('');

            cropX = Math.max(0, Math.min(cropX, img.naturalWidth - 1));
            cropY = Math.max(0, Math.min(cropY, img.naturalHeight - 1));
            cropW = Math.max(1, Math.min(cropW, img.naturalWidth - cropX));
            cropH = Math.max(1, Math.min(cropH, img.naturalHeight - cropY));

            const offscreen = document.createElement('canvas');
            offscreen.width = Math.round(cropW);
            offscreen.height = Math.round(cropH);
            const ctx = offscreen.getContext('2d');

            ctx.drawImage(img, cropX, cropY, cropW, cropH, 0, 0, Math.round(cropW), Math.round(cropH));

            const croppedDataUrl = offscreen.toDataURL('image/png');
            const newImg = new Image();
            newImg.onload = () => {
                this.images[canvasId] = newImg;
                this.render(canvasId, {
                    width: newImg.naturalWidth,
                    height: newImg.naturalHeight,
                    rotationDegrees: 0,
                    opacity: 100
                }, null, 1.0);
                resolve(croppedDataUrl);
            };
            newImg.onerror = () => resolve('');
            newImg.src = croppedDataUrl;
        });
    },

    applyResize: function (canvasId, newW, newH) {
        return new Promise((resolve) => {
            const img = this.images[canvasId];
            if (!img) return resolve('');

            const offscreen = document.createElement('canvas');
            offscreen.width = newW;
            offscreen.height = newH;
            const ctx = offscreen.getContext('2d');
            ctx.imageSmoothingEnabled = true;
            ctx.imageSmoothingQuality = 'high';

            ctx.drawImage(img, 0, 0, img.naturalWidth, img.naturalHeight, 0, 0, newW, newH);

            const resizedDataUrl = offscreen.toDataURL('image/png');
            const newImg = new Image();
            newImg.onload = () => {
                this.images[canvasId] = newImg;
                this.render(canvasId, {
                    width: newW,
                    height: newH,
                    rotationDegrees: 0,
                    opacity: 100
                }, null, 1.0);
                resolve(resizedDataUrl);
            };
            newImg.src = resizedDataUrl;
        });
    },

    convertFormat: function (dataUrl, format, quality) {
        return new Promise((resolve) => {
            const img = new Image();
            img.onload = () => {
                const offscreen = document.createElement('canvas');
                offscreen.width = img.naturalWidth;
                offscreen.height = img.naturalHeight;
                const ctx = offscreen.getContext('2d');

                if (format === 'image/jpeg') {
                    ctx.fillStyle = '#FFFFFF';
                    ctx.fillRect(0, 0, offscreen.width, offscreen.height);
                }

                ctx.drawImage(img, 0, 0);
                resolve(offscreen.toDataURL(format, quality));
            };
            img.src = dataUrl;
        });
    },

    getImageDimensions: function(dataUrl) {
        return new Promise((resolve) => {
            const img = new Image();
            img.onload = () => resolve([img.naturalWidth, img.naturalHeight]);
            img.onerror = () => resolve([1024, 768]);
            img.src = dataUrl;
        });
    },

    exportImage: function (canvasId, fileName, format, quality) {
        const img = this.images[canvasId];
        if (!img) return;

        const offscreen = document.createElement('canvas');
        offscreen.width = img.naturalWidth;
        offscreen.height = img.naturalHeight;
        const ctx = offscreen.getContext('2d');

        if (format === 'image/jpeg') {
            ctx.fillStyle = '#FFFFFF';
            ctx.fillRect(0, 0, offscreen.width, offscreen.height);
        }

        ctx.drawImage(img, 0, 0);
        const mimeType = format || 'image/png';
        const dataUrl = offscreen.toDataURL(mimeType, quality || 0.92);

        const link = document.createElement('a');
        link.download = fileName || 'edited-image.png';
        link.href = dataUrl;
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
    },

    getSnapshot: function (canvasId) {
        const img = this.images[canvasId];
        if (!img) return '';
        const offscreen = document.createElement('canvas');
        offscreen.width = img.naturalWidth;
        offscreen.height = img.naturalHeight;
        const ctx = offscreen.getContext('2d');
        ctx.drawImage(img, 0, 0);
        return offscreen.toDataURL('image/png');
    }
};
