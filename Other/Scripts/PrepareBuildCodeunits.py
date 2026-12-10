import os
from PIL import Image, ImageDraw
from ScriptCollection.TFCPS.TFCPS_Generic import  TFCPS_Generic_CLI,TFCPS_Generic_Functions

# The logo of OpenDMS: two sheets of paper lying on top of each other on a tile, the front one with a folded corner and
# three lines of text. It is defined once here as a list of simple shapes in a coordinate-system of 64x64 units, so the
# vector-graphic and the raster-graphics always show exactly the same picture.
LOGO_NAME = "OpenDMSLogo"
LOGO_SIZE_IN_UNITS = 64
# The colors are the primary color of the theme (see Other/Resources/Theme/material-theme.json) and its light tone.
LOGO_TILE_COLOR = "#415F91"
LOGO_BACK_SHEET_COLOR = "#AAC7FF"
LOGO_FRONT_SHEET_COLOR = "#FFFFFF"
# A shape is either ("rounded-rectangle", left, top, right, bottom, radius, color) or ("polygon", points, color).
LOGO_SHAPES = [
    ("rounded-rectangle", 0, 0, 64, 64, 14, LOGO_TILE_COLOR),
    ("polygon", [(16, 10), (32, 10), (42, 20), (42, 48), (16, 48)], LOGO_BACK_SHEET_COLOR),
    ("polygon", [(22, 16), (38, 16), (48, 26), (48, 54), (22, 54)], LOGO_FRONT_SHEET_COLOR),
    ("polygon", [(38, 16), (48, 26), (38, 26)], LOGO_BACK_SHEET_COLOR),
    ("rounded-rectangle", 27, 32, 43, 35, 1.5, LOGO_TILE_COLOR),
    ("rounded-rectangle", 27, 39, 43, 42, 1.5, LOGO_TILE_COLOR),
    ("rounded-rectangle", 27, 46, 37, 49, 1.5, LOGO_TILE_COLOR),
]
LOGO_RASTER_SIZE_IN_PIXELS = 512
# The shapes are painted this many times larger than the result and scaled down afterwards, which gives smooth edges.
LOGO_SUPERSAMPLING_FACTOR = 4
LOGO_ICON_SIZES_IN_PIXELS = [16, 24, 32, 48, 64, 128, 256]
LOGO_JPG_BACKGROUND_COLOR = "#FFFFFF"


def get_logo_as_svg() -> str:
    lines = [f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {LOGO_SIZE_IN_UNITS} {LOGO_SIZE_IN_UNITS}">']
    for shape in LOGO_SHAPES:
        if shape[0] == "rounded-rectangle":
            _, left, top, right, bottom, radius, color = shape
            lines.append(f'  <rect x="{left}" y="{top}" width="{right - left}" height="{bottom - top}" rx="{radius}" fill="{color}"/>')
        else:
            _, points, color = shape
            points_as_string = " ".join(f"{x},{y}" for x, y in points)
            lines.append(f'  <polygon points="{points_as_string}" fill="{color}"/>')
    lines.append("</svg>")
    return "\n".join(lines) + "\n"


def get_logo_as_image(size_in_pixels: int) -> Image.Image:
    painted_size = size_in_pixels * LOGO_SUPERSAMPLING_FACTOR
    scale = painted_size / LOGO_SIZE_IN_UNITS
    image = Image.new("RGBA", (painted_size, painted_size), (0, 0, 0, 0))
    draw = ImageDraw.Draw(image)
    for shape in LOGO_SHAPES:
        if shape[0] == "rounded-rectangle":
            _, left, top, right, bottom, radius, color = shape
            # the right and the bottom edge of a rectangle of pillow belong to the rectangle, in a vector-graphic they do not.
            draw.rounded_rectangle([left * scale, top * scale, right * scale - 1, bottom * scale - 1], radius=radius * scale, fill=color)
        else:
            _, points, color = shape
            draw.polygon([(x * scale, y * scale) for x, y in points], fill=color)
    return image.resize((size_in_pixels, size_in_pixels), Image.Resampling.LANCZOS)


def generate_logo(repository_folder: str) -> None:
    """Generates the logo of the product as vector-graphic and converts it to the raster-formats which are required
    where a vector-graphic can not be used. The result only depends on the constants above, so running this again
    writes the same files."""
    logo_folder = os.path.join(repository_folder, "Other", "Resources", "Logo")
    os.makedirs(logo_folder, exist_ok=True)
    logo_file_without_extension = os.path.join(logo_folder, LOGO_NAME)
    with open(f"{logo_file_without_extension}.svg", "w", encoding="utf-8", newline="\n") as svg_file:
        svg_file.write(get_logo_as_svg())
    logo_as_image = get_logo_as_image(LOGO_RASTER_SIZE_IN_PIXELS)
    logo_as_image.save(f"{logo_file_without_extension}.png", "PNG")
    # jpg has no transparency, so the corners of the tile get a background-color there.
    logo_on_background = Image.new("RGBA", logo_as_image.size, LOGO_JPG_BACKGROUND_COLOR)
    logo_on_background.alpha_composite(logo_as_image)
    logo_on_background.convert("RGB").save(f"{logo_file_without_extension}.jpg", "JPEG", quality=95)
    logo_as_image.save(f"{logo_file_without_extension}.ico", "ICO", sizes=[(size, size) for size in LOGO_ICON_SIZES_IN_PIXELS])


def prepare_build_codeunits():
    t :TFCPS_Generic_Functions= TFCPS_Generic_CLI().parse(__file__)
    t.tfcps_Tools_General.ensure_certificate_authority_for_development_purposes_is_generated(t.repository_folder)
    t.tfcps_Tools_General.generate_certificate_for_development_purposes_for_product(t.repository_folder)
    t.tfcps_Tools_General.generate_tasksfile_from_workspace_file(t.repository_folder)
    t.tfcps_Tools_General.generate_codeunits_overview_diagram(t.repository_folder)
    generate_logo(t.repository_folder)
    t.sc.ensure_docker_network_is_available("opendms_net")
    t.tfcps_Tools_General.pull_images_of_test_services(t.repository_folder,None)

if __name__ == "__main__":
    prepare_build_codeunits()
