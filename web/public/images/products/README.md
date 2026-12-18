# Product Images

Drop product images here to replace the SVG placeholders.

## Naming Convention

Each image file must match the product's **slug** from the database:

```
nebula-pro-laptop.jpg
quantum-wireless-earbuds.jpg
arctic-runner-jacket.jpg
smart-home-hub-pro.jpg
titan-fitness-watch.jpg
studio-reference-headphones.jpg
ceramic-pour-over-set.jpg
carbon-trail-bike.jpg
merino-wool-sweater.jpg
4k-webcam-pro.jpg
scandinavian-desk-lamp.jpg
trail-running-shoes.jpg
portable-dac-amp.jpg
leather-weekender-bag.jpg
mechanical-keyboard.jpg
yoga-mat-premium.jpg
smart-plant-monitor.jpg
wireless-speaker-system.jpg
linen-duvet-cover-set.jpg
uv-c-sanitizer-box.jpg
```

## Supported Formats

- `.jpg` / `.jpeg`
- `.png`
- `.webp` (recommended — best quality/size ratio)
- `.avif`

## Recommended Dimensions

- **Minimum:** 600 x 450 px
- **Ideal:** 800 x 600 px (4:3 ratio matches the card layout)
- **Product detail:** 1200 x 1200 px (1:1 for the detail page)

## How It Works

1. The `ProductImage` component checks if the file exists in this directory
2. If found → shows the real image with hover zoom
3. If not found → shows the branded SVG placeholder
4. You can also set external URLs via the API: `PUT /api/images/products/:id/url`

## Via API

Upload an image directly:
```bash
curl -X POST http://localhost:5000/api/images/products/1 \
  -F "file=@my-laptop-photo.jpg"
```

Set an external URL:
```bash
curl -X PUT http://localhost:5000/api/images/products/1/url \
  -H "Content-Type: application/json" \
  -d '{"imageUrl": "https://example.com/photo.jpg"}'
```
