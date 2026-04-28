from PIL import Image
import os

img_path = r'C:\Du_An_Nho\NRO_CNN\Assets\Sprites\Player\Nam\walk 1.png'

def get_content_bbox(img):
    img = img.convert("RGBA")
    data = img.getdata()
    left, top, right, bottom = img.width, img.height, 0, 0
    found = False
    for y in range(img.height):
        for x in range(img.width):
            pixel = data[y * img.width + x]
            if pixel[3] > 0 and (pixel[0] < 250 or pixel[1] < 250 or pixel[2] < 250):
                left = min(left, x)
                top = min(top, y)
                right = max(right, x)
                bottom = max(bottom, y)
                found = True
    if found:
        return (left, top, right + 1, bottom + 1)
    return None

if os.path.exists(img_path):
    with Image.open(img_path) as img:
        print(f"Full image size: {img.size}")
        # Assuming 2 rows, 4 columns
        rows = 2
        cols = 4
        fw = img.width // cols
        fh = img.height // rows
        for r in range(rows):
            for c in range(cols):
                frame = img.crop((c * fw, r * fh, (c + 1) * fw, (r + 1) * fh))
                bbox = get_content_bbox(frame)
                if bbox:
                    w = bbox[2] - bbox[0]
                    h = bbox[3] - bbox[1]
                    print(f"Row {r} Col {c}: bbox={bbox}, size={w}x{h}")
                else:
                    print(f"Row {r} Col {c}: empty")
else:
    print("walk 1.png not found")
