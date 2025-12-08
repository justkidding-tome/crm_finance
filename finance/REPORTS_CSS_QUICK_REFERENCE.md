# Reports Page - CSS Features Quick Reference

## ?? Visual Features

### Color Palette
```
Primary Blue:        #3b82f6
Hover Blue:          #2563eb
Dark Blue:           #1d4ed8
Light Blue:          #0369a1
Pale Blue:           #7dd3fc

Success Green:       #10b981
Light Green:         #d1fae5

Danger Red:          #ef4444
Warning Orange:      #f97316
Light Orange:        #fed7aa

Neutral Gray:        #64748b
Light Gray:          #e2e8f0
Very Light Gray:     #f8fafc

Text Dark:           #0f172a
Text Light:          #64748b
```

### Animations Available

#### 1. Float Animation
```css
/* Element floats up and down smoothly */
animation: float 3s ease-in-out infinite;

/* Applied to: Header icon, Heatmap title icon, Empty state icon */
```

#### 2. Slide Down Animation
```css
/* Slides in from top */
animation: slideDown 0.4s ease-out;

/* Applied to: Filter panel */
```

#### 3. Slide Up Animation
```css
/* Slides in from bottom */
animation: slideUp 0.4s ease-out;

/* Applied to: Correlations section, Heatmap section */
```

#### 4. Fade In Animation
```css
/* Fades in smoothly */
animation: fadeIn 0.3s ease-out;

/* Applied to: Filter content */
```

#### 5. Tooltip Appear Animation
```css
/* Bouncy entrance with scale */
animation: tooltipAppear 0.3s ease-out;

/* Applied to: Tooltip text on hover */
```

#### 6. Pulse Animation
```css
/* Gentle pulsing for attention */
animation: pulse 1.5s ease-in-out infinite;

/* Applied to: Export button (exporting state) */
```

#### 7. Spin Animation
```css
/* Spinning rotation */
animation: spin 1s linear infinite;

/* Applied to: Loading spinner */
```

---

## ?? Interactive Effects

### Hover Effects

#### Stat Box
- Top border scales in from left
- Number scales up and changes color
- Card lifts with translateY(-4px)
- Shadow enhances

#### Correlation Value
- Scales to 1.05x
- Color-specific box shadow appears
- Icon scales up
- Border becomes visible

#### Strength Badge
- Lifts up (translateY -2px)
- Box shadow appears
- Smooth color transitions

#### Heatmap Cell
- Scales to 1.08x
- Overlay effect appears
- Box shadow enhances
- Text remains readable

#### Export Button
- Background gradient shifts darker
- Ripple effect emanates from center
- Box shadow enhances
- Lifts up (translateY -2px)

#### Filter Elements
- Hover highlights appear
- Scale effects on checkboxes
- Icon rotations on filter title

---

## ? Accessibility Features

### Keyboard Navigation
- All buttons have visible focus outlines
- Focus outline-offset ensures visibility
- Tab order flows naturally
- No keyboard traps

### Focus States
```css
/* Applied to: All interactive elements */
outline: 2px solid <color>;
outline-offset: 2px;
```

### Reduced Motion Support
```css
@media (prefers-reduced-motion: reduce) {
    /* All animations disabled */
    /* All transitions shortened to 0.01ms */
}
```

### High Contrast Support
```css
@media (prefers-contrast: more) {
    /* Stronger borders on badges and values */
    /* Bolder font weights on buttons */
}
```

### Color Contrast
- All text meets WCAG AA standards
- Color is not the only indicator
- Sufficient contrast ratios throughout

---

## ?? Responsive Breakpoints

### Large Devices (1024px+)
- Full layout
- 2-column stats grid
- Normal spacing

### Tablets (768px - 1024px)
- Optimized padding
- Improved table fonts
- Better touch targets

### Mobile (480px - 768px)
- Single column layouts
- Full-width buttons
- Stacked controls
- Improved spacing

### Small Mobile (<480px)
- Minimal padding
- Reduced font sizes
- Single column everywhere
- Scrollable tables

---

## ??? Print Styles

### Hidden on Print
- Header navigation
- Filter panels
- Export buttons
- Action buttons

### Optimized for Print
- White backgrounds
- Removed shadows
- Page break handling
- Proper margins
- Black text

---

## ?? Data Visualization

### Correlation Value Colors

#### Positive Correlation
```
Color: Green gradient (#d1fae5 to #a7f3d0)
Text: #065f46
Border: #6ee7b7
Icon: Arrow up (fa-arrow-up)
```

#### Negative Correlation
```
Color: Red gradient (#fee2e2 to #fecaca)
Text: #991b1b
Border: #fca5a5
Icon: Arrow down (fa-arrow-down)
```

#### Weak Correlation
```
Color: Gray gradient (#f3f4f6 to #e5e7eb)
Text: #4b5563
Border: #d4dce6
Icon: Equals (fa-equals)
```

### Strength Badge Colors

#### Very Strong (0.8-1.0)
```
Background: Green gradient (#d1fae5 to #a7f3d0)
Text: #065f46
Border: #6ee7b7
```

#### Strong (0.6-0.8)
```
Background: Blue gradient (#dbeafe to #bfdbfe)
Text: #0c4a6e
Border: #7dd3fc
```

#### Moderate (0.4-0.6)
```
Background: Yellow gradient (#fef3c7 to #fde68a)
Text: #92400e
Border: #fcd34d
```

#### Weak (0.0-0.4)
```
Background: Gray gradient (#f3f4f6 to #e5e7eb)
Text: #4b5563
Border: #d4dce6
```

### Heatmap Cell Colors

#### Strong Positive (0.7-1.0)
```
Background: Blue gradient (#0369a1 to #075985)
Text: White
Border: #0c4a6e
```

#### Moderate Positive (0.4-0.7)
```
Background: Light blue gradient (#7dd3fc to #38bdf8)
Text: #0c4a6e
Border: #0284c7
```

#### Weak/None (-0.4-0.4)
```
Background: Gray gradient (#e2e8f0 to #cbd5e1)
Text: #64748b
Border: #cbd5e1
```

#### Moderate Negative (-0.7 to -0.4)
```
Background: Orange gradient (#fed7aa to #fdba74)
Text: #92400e
Border: #fb923c
```

#### Strong Negative (-1.0 to -0.7)
```
Background: Dark orange gradient (#f97316 to #ea580c)
Text: White
Border: #c2410c
```

---

## ?? Spacing System

### Padding
- Extra Small: 0.5rem
- Small: 0.75rem
- Medium: 1rem
- Large: 1.25rem
- Extra Large: 1.5rem
- 2X Large: 2rem

### Gaps
- Small: 0.5rem
- Medium: 0.75rem
- Large: 1rem
- Extra Large: 1.5rem
- 2X Large: 2rem

---

## ?? Typography

### Font Sizes
- Extra Small: 0.75rem (12px)
- Small: 0.8rem (13px)
- Base: 0.85rem (14px)
- Medium: 0.9rem (14.4px)
- Large: 0.95rem (15.2px)
- X Large: 1rem (16px)
- 2X Large: 1.25rem (20px)
- 3X Large: 1.5rem (24px)
- 4X Large: 2rem (32px)

### Font Weights
- Regular: 400
- Medium: 500
- Semibold: 600
- Bold: 700
- Extra Bold: 800

### Letter Spacing
- Tight: -0.03em to -0.01em
- Normal: 0em
- Wide: 0.05em to 0.08em

---

## ?? Transition Timings

### Fast Transitions
- Duration: 0.2s
- Use case: Hover effects, small animations

### Standard Transitions
- Duration: 0.3s
- Use case: Modal animations, tooltips

### Slow Transitions
- Duration: 0.4s
- Use case: Page transitions, panel opening

### Very Slow Transitions
- Duration: 0.6s
- Use case: Ripple effects

---

## ?? Dark Mode Ready

The CSS uses CSS custom properties approach, making it easy to add dark mode:

```css
/* Add to stylesheet */
@media (prefers-color-scheme: dark) {
    :root {
        --bg-primary: #1f2937;
        --bg-secondary: #111827;
        --text-primary: #f3f4f6;
        --text-secondary: #d1d5db;
        /* ... more variables */
    }
}
```

---

## ?? Performance Tips

1. **GPU Acceleration**: Uses `transform` and `opacity` for animations (no layout reflow)
2. **Efficient Selectors**: No overly complex CSS selectors
3. **Hardware Acceleration**: Leverages `translate3d` where needed
4. **Optimized Shadows**: Uses `box-shadow` sparingly
5. **CSS Variables**: Enable easy theme switching

---

## ?? Browser Support

| Feature | Chrome | Firefox | Safari | Edge |
|---------|--------|---------|--------|------|
| Gradients | ? | ? | ? | ? |
| Animations | ? | ? | ? | ? |
| Flexbox | ? | ? | ? | ? |
| Grid | ? | ? | ? | ? |
| Media Queries | ? | ? | ? | ? |
| Transforms | ? | ? | ? | ? |
| Backdrop Filter | ? | ?? | ? | ? |

---

## ?? Usage Examples

### Adding Floating Animation
```html
<div class="header-icon">??</div>
<!-- Automatically floats -->
```

### Using Tooltips
```html
<div class="tooltip-container">
    <span class="correlation-value positive">0.92</span>
    <span class="tooltip-text">
        A very strong positive correlation...
    </span>
</div>
```

### Creating Stat Boxes
```html
<div class="stat-box">
    <div class="stat-number">42</div>
    <div class="stat-label">Total Correlations</div>
</div>
```

### Styling Heatmap Cells
```html
<td class="heatmap-cell cell-strong-positive" title="Correlation info">0.92</td>
```

---

**Last Updated**: 2024
**CSS Version**: 2.0 (Enhanced)
**Total Lines**: 1000+
**Total Classes**: 100+
**Animation Count**: 7
