import SleepChart from '../components/SleepChart';
import EmotionalRadar from '../components/EmotionalRadar';
import MentorChat from '../components/MentorChat';

// Sample data - in a real app, this would come from your API
const sampleSleepData = [
  {
    date: '2025-12-17T00:00:00Z',
    deepSleepDuration: '01:45:00',
    remSleepDuration: '01:30:00',
    lightSleepDuration: '04:30:00',
    awakeDuration: '00:30:00',
  },
  {
    date: '2025-12-18T00:00:00Z',
    deepSleepDuration: '02:00:00',
    remSleepDuration: '01:45:00',
    lightSleepDuration: '04:15:00',
    awakeDuration: '00:20:00',
  },
  {
    date: '2025-12-19T00:00:00Z',
    deepSleepDuration: '01:30:00',
    remSleepDuration: '01:15:00',
    lightSleepDuration: '04:45:00',
    awakeDuration: '00:25:00',
  },
];

const sampleEmotionData = [
  { valence: 0.5, arousal: 0.7, timestamp: '2025-12-17T12:00:00Z' },
  { valence: 0.3, arousal: 0.8, timestamp: '2025-12-18T12:00:00Z' },
  { valence: 0.7, arousal: 0.5, timestamp: '2025-12-19T12:00:00Z' },
];

const Dashboard: React.FC = () => {
  return (
    <div className="min-h-screen bg-gray-100 p-4 md:p-8">
      <header className="mb-8">
        <h1 className="text-3xl font-bold text-gray-900">Life Dashboard</h1>
        <p className="text-gray-600">Track and optimize your life</p>
      </header>

      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6 mb-6">
        <div className="space-y-6">
          <SleepChart data={sampleSleepData} />
          <EmotionalRadar data={sampleEmotionData} />
        </div>
        <div>
          <MentorChat />
        </div>
      </div>
    </div>
  );
};

export default Dashboard;
