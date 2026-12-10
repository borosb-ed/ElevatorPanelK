using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElevatorPanel.ViewModels
{
    public class ElevatorViewModel : ViewModelBase
    {
        private int _currentFloor;
        private string _message;
        private DoorState _door;
        private int _passengerCount;
        private bool _isServiceMode;

        public int CurrentFloor
        {
            get { return _currentFloor; }
            set
            {
                _currentFloor = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(FloorName));
                OnPropertyChanged(nameof(StatusText));
            }
        }

        public string FloorName
        {
            get
            {
                if (CurrentFloor == 0)
                {
                    return "Ground Floor";
                }
                else if (CurrentFloor == 5)
                {
                    return "Top Floor";
                }
                else
                {
                    return "Floor " + _currentFloor;
                }
            }
        }

        public string Message
        {
            get { return _message; }
            set
            {
                _message = value;
                OnPropertyChanged();
            }
        }

        public DoorState Door
        {
            get { return _door; }
            set
            {
                _door = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(StatusText));
            }
        }

        public int PassengerCount
        {
            get { return _passengerCount; }
            set
            {
                _passengerCount = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TotalWeight));
                OnPropertyChanged(nameof(WeightColor));
                OnPropertyChanged(nameof(StatusText));
            }
        }

        public int TotalWeight { get { return _passengerCount * 75; } }
        public bool IsOverLoaded { get { return TotalWeight > 400; } }

        public string WeightColor
        {
            get { return IsOverLoaded ? "Red" : "Black"; }
        }
        public bool IsServiceMode
        {
            get { return _isServiceMode; }
            set
            {
                _isServiceMode = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(StatusText));
                Message = string.Empty;
            }
        }

        public string StatusText
        {
            get
            {
                if (IsServiceMode)
                    return "Out of service";
                if (IsOverLoaded)
                    return "Overloaded";
                if (Door == DoorState.Open)
                    return "Door open";
                return $"Ready: Floor {_currentFloor}";
            }
        }

        public RelayCommand UpCommand { get; }
        public RelayCommand DownCommand { get; }
        public RelayCommand OpenDoorCommand { get; }
        public RelayCommand CloseDoorCommand { get; }
        public RelayCommand PassengerInCommand { get; }
        public RelayCommand PassengerOutCommand { get; }
        public ElevatorViewModel()
        {
            CurrentFloor = 0;
            Message = string.Empty;
            Door = DoorState.Closed;
            PassengerCount = 0;
            IsServiceMode = false;
            UpCommand = new RelayCommand(MoveUp);
            DownCommand = new RelayCommand(() => MoveDown());
            OpenDoorCommand = new RelayCommand(OpenDoor);
            CloseDoorCommand = new RelayCommand(CloseDoor);
            PassengerInCommand = new RelayCommand(PassengerIn);
            PassengerOutCommand = new RelayCommand(PassengerOut);
        }

        public void MoveUp()
        {
            if (!IsReadyToMove())
                return;

            if (CurrentFloor < 5)
            {
                CurrentFloor++;
                Message = string.Empty;
            }
            else
            {
                Message = "This is the top floor";
            }
        }

        public void MoveDown()
        {
            if (!IsReadyToMove())
                return;

            if (CurrentFloor > 0)
            {
                CurrentFloor--;
                Message = string.Empty;
            }
            else
            {
                Message = "This is the ground floor";
            }
        }

        public void OpenDoor()
        {
            Door = DoorState.Open;
            Message = string.Empty;
        }

        public void CloseDoor()
        {
            Door = DoorState.Closed;
            Message = string.Empty;
        }

        private bool IsReadyToMove()
        {
            if (IsServiceMode)
            {
                Message = "The elevator is out of service";
                return false;
            }
            else if (IsOverLoaded)
            {
                Message = "The the elevator is overloaded";
                return false;
            }
            else if (Door == DoorState.Open)
            {
                Message = "Close the door first";
                return false;
            }

            return true;
        }

        public void PassengerIn()
        {
            if (Door == DoorState.Closed)
            {
                Message = "Open the door first";
            }
            else if (IsOverLoaded)
            {
                Message = "The elevator is overloaded";
            }
            else
            {
                PassengerCount++;
                Message = string.Empty;
            }
        }

        public void PassengerOut()
        {
            if (Door == DoorState.Closed)
            {
                Message = "Open the door first";
            }
            else if (PassengerCount == 0)
            {
                Message = "The elevator is empty";
            }
            else
            {
                PassengerCount--;
                Message = string.Empty;
            }
        }
    }
}
