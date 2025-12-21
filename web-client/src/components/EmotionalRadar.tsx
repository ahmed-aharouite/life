import {
  Radar,
  RadarChart,
  PolarGrid,
  PolarAngleAxis,
  PolarRadiusAxis,
  ResponsiveContainer,
  Tooltip,
  Legend,
} from 'recharts';

interface EmotionData {
  valence: number;
  arousal: number;
  timestamp: string;
}

interface EmotionalRadarProps {
  data: EmotionData[];
}

const EmotionalRadar: React.FC<EmotionalRadarProps> = ({ data }) => {
  // Transform data for the radar chart
  const chartData = [
    { subject: 'Valence', A: 0, B: 0, fullMark: 1 },
    { subject: 'Arousal', A: 0, B: 0, fullMark: 1 },
  ];

  if (data.length > 0) {
    const latestData = data[data.length - 1];
    chartData[0].A = (latestData.valence + 1) / 2; // Normalize to 0-1
    chartData[1].A = latestData.arousal;
  }

  // Add some sample data for the target/ideal state
  chartData[0].B = 0.8; // Target valence
  chartData[1].B = 0.6; // Target arousal

  return (
    <div className="bg-white rounded-lg shadow p-6 h-96">
      <h2 className="text-xl font-semibold mb-4">Emotional State</h2>
      <div className="h-80">
        <ResponsiveContainer width="100%" height="100%">
          <RadarChart cx="50%" cy="50%" outerRadius="80%" data={chartData}>
            <PolarGrid />
            <PolarAngleAxis dataKey="subject" />
            <PolarRadiusAxis angle={30} domain={[0, 1]} />
            <Tooltip 
              formatter={(value: any) => {
                const numValue = Array.isArray(value) ? value[0] : value;
                return [typeof numValue === 'number' ? numValue.toFixed(2) : numValue];
              }}
            />
            <Legend />
            <Radar
              name="Current"
              dataKey="A"
              stroke="#3b82f6"
              fill="#3b82f6"
              fillOpacity={0.6}
            />
            <Radar
              name="Target"
              dataKey="B"
              stroke="#10b981"
              fill="#10b981"
              fillOpacity={0.3}
              strokeDasharray="5 5"
            />
          </RadarChart>
        </ResponsiveContainer>
      </div>
      <div className="mt-4 text-sm text-gray-600">
        <p>Valence: Measures how positive or negative you feel (-1 to 1)</p>
        <p>Arousal: Measures your energy level (0 to 1)</p>
      </div>
    </div>
  );
};

export default EmotionalRadar;
