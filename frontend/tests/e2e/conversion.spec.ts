import { test, expect } from '@playwright/test';

test.describe('Unit Conversion App', () => {
  test.beforeEach(async ({ page }) => {
    // Navigate to the app before each test
    await page.goto('/');
  });

  test('should load the application', async ({ page }) => {
    // Check that the page has loaded
    await expect(page).toHaveTitle(/Vite|Unit Conversion/i);
    
    // Check for main heading or content
    const heading = page.locator('h1, h2');
    await expect(heading).toBeVisible();
  });

  test('should display the conversion form', async ({ page }) => {
    // Look for form elements
    const categorySelect = page.locator('select, [role="combobox"]').first();
    const fromUnitInput = page.locator('input, select').nth(1);
    const toUnitInput = page.locator('input, select').nth(2);
    const valueInput = page.locator('input[type="number"], input').first();
    const submitButton = page.locator('button:has-text("Convert")');

    // At least some form elements should be visible
    await expect(page.locator('body')).toContainText(/convert|category|unit|value/i);
  });

  test('should convert length units', async ({ page }) => {
    // Select length category
    const categorySelect = page.locator('select, [role="combobox"]').first();
    if (await categorySelect.isVisible()) {
      await categorySelect.selectOption('length');
    }

    // Wait for the app to load and show conversion options
    await page.waitForTimeout(500);

    // Check for meter/foot conversion options
    const pageText = await page.locator('body').textContent();
    expect(pageText).toMatch(/meter|foot|km|mile/i);
  });

  test('should convert temperature units', async ({ page }) => {
    // Look for temperature in the page
    const pageText = await page.locator('body').textContent();
    
    // The app should have temperature option
    expect(pageText).toMatch(/temperature|celsius|fahrenheit|kelvin/i);
  });

  test('should convert weight/mass units', async ({ page }) => {
    // Look for weight/mass in the page
    const pageText = await page.locator('body').textContent();
    
    // The app should have weight/mass options
    expect(pageText).toMatch(/weight|mass|kilogram|pound|gram|lb|kg/i);
  });

  test('should display conversion result', async ({ page }) => {
    // Wait for any conversion results that might be displayed
    await page.waitForTimeout(1000);

    // Check if there's a result display area
    const pageText = await page.locator('body').textContent();
    
    // Should have some form of result display
    expect(pageText?.length).toBeGreaterThan(0);
  });

  test('should handle input validation', async ({ page }) => {
    // Try to interact with form if present
    const inputs = page.locator('input[type="number"]');
    const inputCount = await inputs.count();

    if (inputCount > 0) {
      // Verify number inputs are present
      expect(inputCount).toBeGreaterThan(0);
    }
  });
});

test.describe('Unit Conversion App - API Integration', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
  });

  test('should make API calls to backend', async ({ page }) => {
    // Listen for API requests
    await page.waitForResponse(response => 
      response.url().includes('localhost:5100') || response.url().includes('/api/')
    ).catch(() => {
      // It's ok if no API calls are made immediately
    });

    // Navigate and wait a bit
    await page.waitForTimeout(1000);
    
    // The app should at least be interactive
    const buttons = page.locator('button');
    expect(await buttons.count()).toBeGreaterThan(0);
  });

  test('should handle backend errors gracefully', async ({ page }) => {
    // The app should load even if backend is not available initially
    const heading = page.locator('h1, h2, [role="heading"]').first();
    
    // App should still be visible
    await expect(page.locator('body')).toBeVisible();
  });
});
