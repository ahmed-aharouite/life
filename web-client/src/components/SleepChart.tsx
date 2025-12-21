import {
  AreaChart,
  Area,
  XAxis,
  YAxis,
  CartesianGrid,
  Tooltip,
  ResponsiveContainer,
  Legend,
} from 'recharts';

interface SleepData {
  date: string;
  deepSleepDuration: string;
  remSleepDuration: string;
  lightSleepDuration: string;
  awakeDuration: string;
}

interface SleepChartProps {
  data: SleepData[];
}

const formatDuration = (duration: string): number => {
  // Convert "hh:mm:ss" to hours as a number
  const [hours, minutes] = duration.split(':').map(Number);
  return hours + minutes / 60;
};

const SleepChart: React.FC<SleepChartProps> = ({ data }) => {
  // Transform data for the chart
  const chartData = data.map((item) => ({
    date: new Date(item.date).toLocaleDateString(),
    'Deep Sleep': formatDuration(item.deepSleepDuration),
    'REM Sleep': formatDuration(item.remSleepDuration),
    'Light Sleep': formatDuration(item.lightSleepDuration),
    'Awake': formatDuration(item.awakeDuration),
  }));

  return (
    <div className="bg-white rounded-lg shadow p-6 h-96">
      <h2 className="text-xl font-semibold mb-4">Sleep Architecture</h2>
      <div className="h-80">
        <ResponsiveContainer width="100%" height="100%">
          <AreaChart
            data={chartData}
            margin={{ top: 10, right: 30, left: 0, bottom: 0 }}
          >
            <CartesianGrid strokeDasharray="3 3" />
            <XAxis 
              dataKey="date" 
              tick={{ fontSize: 12 }}
            />
            <YAxis 
              label={{ value: 'Hours', angle: -90, position: 'insideLeft' }}
              tick={{ fontSize: 12 }}
            />
            <Tooltip 
              formatter={(value) => [`${Number(value).toFixed(2)} hours`, '']}
              labelFormatter={(label) => `Date: ${label}`}
            />
            <Legend />
            <Area
              type="monotone"
              dataKey="Deep Sleep"
              stackId="1"
              stroke="#3b82f6"
              fill="#93c5fd"
            />
            <Area
              type="monotone"
              dataKey="REM Sleep"
              stackId="1"
              stroke="#8b5cf6"
              fill="#c4b5fd"
            />
            <Area
              type="monotone"
              dataKey="Light Sleep"
              stackId="1"
              stroke="#10b981"
              fill="#6ee7b7"
            />
            <Area
              type="monotone"
              dataKey="Awake"
              stackId="1"
              stroke="#f59e0b"
              fill="#fcd34d"
            />
          </AreaChart>
        </ResponsiveContainer>
      </div>
    </div>
  );
};

export default SleepChart;
