import { create } from 'zustand';
import { devtools, persist } from 'zustand/middleware';

interface SleepData {
  bedTime: string;
  wakeTime: string;
  deepSleepDuration: string;
  remSleepDuration: string;
  lightSleepDuration: string;
  awakeDuration: string;
  hrv?: number;
  restingHeartRate?: number;
  date: string;
}

interface JournalEntry {
  id: string;
  trigger: string;
  automaticThought: string;
  distortion: string;
  rationalResponse: string;
  moodBefore: {
    valence: number;
    arousal: number;
  };
  moodAfter?: {
    valence: number;
    arousal: number;
  };
  timestamp: string;
}

interface DataState {
  // Sleep data
  sleepData: SleepData[];
  addSleepData: (data: Omit<SleepData, 'date'>) => void;
  
  // Journal entries
  journalEntries: JournalEntry[];
  addJournalEntry: (entry: Omit<JournalEntry, 'id' | 'timestamp'>) => void;
  updateJournalEntry: (id: string, updates: Partial<JournalEntry>) => void;
  
  // UI state
  currentPersona: string;
  setCurrentPersona: (persona: string) => void;
  
  // Loading states
  isLoading: boolean;
  setIsLoading: (isLoading: boolean) => void;
  
  // Error state
  error: string | null;
  setError: (error: string | null) => void;
}

const useDataStore = create<DataState>()(
  devtools(
    persist(
      (set) => ({
        // Initial state
        sleepData: [],
        journalEntries: [],
        currentPersona: 'default',
        isLoading: false,
        error: null,
        
        // Actions
        addSleepData: (data) =>
          set((state) => ({
            sleepData: [
              ...state.sleepData,
              {
                ...data,
                date: new Date().toISOString(),
              },
            ],
          })),
          
        addJournalEntry: (entry) =>
          set((state) => ({
            journalEntries: [
              ...state.journalEntries,
              {
                ...entry,
                id: crypto.randomUUID(),
                timestamp: new Date().toISOString(),
              },
            ],
          })),
          
        updateJournalEntry: (id, updates) =>
          set((state) => ({
            journalEntries: state.journalEntries.map((entry) =>
              entry.id === id ? { ...entry, ...updates } : entry
            ),
          })),
          
        setCurrentPersona: (persona) => set({ currentPersona: persona }),
        setIsLoading: (isLoading) => set({ isLoading }),
        setError: (error) => set({ error }),
      }),
      {
        name: 'life-app-storage', // name of the item in the storage (must be unique)
        // You can whitelist or blacklist which parts of the state to persist
        // partialize: (state) => ({
        //   sleepData: state.sleepData,
        //   journalEntries: state.journalEntries,
        //   currentPersona: state.currentPersona,
        // }),
      }
    )
  )
);

export default useDataStore;
