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

        public int CurrentFloor
        {
            get { return _currentFloor; }
            set
            {
                _currentFloor = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(FloorName));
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
            }
        }

        public RelayCommand UpCommand { get; }
        public RelayCommand DownCommand { get; }
        public RelayCommand OpenDoorCommand { get; }
        public RelayCommand CloseDoorCommand { get; }
        public ElevatorViewModel()
        {
            CurrentFloor = 0;
            Message = string.Empty;
            Door = DoorState.Closed;
            UpCommand = new RelayCommand(MoveUp);
            DownCommand = new RelayCommand(() => MoveDown());
            OpenDoorCommand = new RelayCommand(OpenDoor);
            CloseDoorCommand = new RelayCommand(CloseDoor);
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
            if(Door == DoorState.Open)
            {
                Message = "Close the door first";
                return false;
            }
            return true;
        }
    }
}
