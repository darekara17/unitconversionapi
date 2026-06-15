import { useMemo, useState } from 'react';
import './App.css';

const categoryUnits = {
  length: ['meter', 'kilometer', 'centimeter', 'millimeter', 'inch', 'foot', 'yard', 'mile'],
  temperature: ['celsius', 'fahrenheit', 'kelvin'],
  weight: ['kilogram', 'gram', 'milligram', 'pound', 'ounce', 'ton', 'stone'],
  mass: ['kilogram', 'gram', 'milligram', 'pound', 'ounce', 'ton', 'stone'],
};

const categoryLabels = {
  length: 'Length',
  temperature: 'Temperature',
  weight: 'Weight',
  mass: 'Mass',
};

function App() {
  const [category, setCategory] = useState('length');
  const [fromUnit, setFromUnit] = useState('meter');
  const [toUnit, setToUnit] = useState('foot');
  const [value, setValue] = useState('1');
  const [result, setResult] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);

  const units = useMemo(() => categoryUnits[category], [category]);

  const handleCategoryChange = (nextCategory: string) => {
    setCategory(nextCategory);
    setFromUnit(categoryUnits[nextCategory][0]);
    setToUnit(categoryUnits[nextCategory][1] ?? categoryUnits[nextCategory][0]);
    setResult(null);
    setError(null);
  };

  const handleConvert = async () => {
    setError(null);
    setResult(null);

    const numericValue = Number(value);
    if (Number.isNaN(numericValue)) {
      setError('Please enter a valid number to convert.');
      return;
    }

    setLoading(true);

    try {
      const response = await fetch('http://localhost:5100/api/conversion', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({
          category,
          fromUnit,
          toUnit,
          value: numericValue,
        }),
      });

      const payload = await response.json();
      if (!response.ok) {
        setError(payload.error ?? 'Conversion failed.');
      } else {
        setResult(`${payload.inputValue} ${payload.fromUnit} = ${payload.outputValue} ${payload.toUnit}`);
      }
    } catch (caught) {
      setError('Unable to reach the conversion API. Make sure the backend is running.');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="app-shell">
      <div className="card">
        <h1>Unit Conversion</h1>
        <p>Select a category, units, and a value to convert.</p>

        <label>
          Category
          <select value={category} onChange={(event) => handleCategoryChange(event.target.value)}>
            {Object.entries(categoryLabels).map(([key, label]) => (
              <option key={key} value={key}>
                {label}
              </option>
            ))}
          </select>
        </label>

        <label>
          From unit
          <select value={fromUnit} onChange={(event) => setFromUnit(event.target.value)}>
            {units.map((unit) => (
              <option key={unit} value={unit}>
                {unit}
              </option>
            ))}
          </select>
        </label>

        <label>
          To unit
          <select value={toUnit} onChange={(event) => setToUnit(event.target.value)}>
            {units.map((unit) => (
              <option key={unit} value={unit}>
                {unit}
              </option>
            ))}
          </select>
        </label>

        <label>
          Value
          <input type="text" value={value} onChange={(event) => setValue(event.target.value)} />
        </label>

        <button type="button" onClick={handleConvert} disabled={loading}>
          {loading ? 'Converting…' : 'Convert'}
        </button>

        {error ? <div className="status error">{error}</div> : null}
        {result ? <div className="status success">{result}</div> : null}
      </div>
    </div>
  );
}

export default App;
