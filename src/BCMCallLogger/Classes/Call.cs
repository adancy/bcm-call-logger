using System;
using System.Collections;
using System.Text;

namespace BCMCallLogger.Classes {

	public enum CallTypes {
		Incoming,
		Outgoing,
		FromTransfer,
		Unknown
	}

	public enum CallResults {
		Transferred,
		Abandoned,
		Released,
		NoAnswer,
		Unknown
	}

	public class Call {

		public Call() {
		}

		public Call( int id, DateTime dateCallDateTime, string strLine, string strStation, CallTypes strType, CallResults strResult, string strCalledId, string strCallerId, int ringDuration, int holdDuration, int callDuration ) {
			mId = id;
            mCallDateTime = dateCallDateTime;
            mLine = strLine;
            mStation = strStation;
            mType = strType;
            mResult = strResult;
            mCallerId = strCallerId;
            mCalledId = strCalledId;
            mRingDuration = new TimeSpan( 0, 0, ringDuration);
            mHoldDuration = new TimeSpan(0, 0, holdDuration);
            mCallDuration = new TimeSpan(0, 0, callDuration);
		}

		protected int mId;
		public int Id {
			get { return mId; }
			set { mId = value; }
		}

		protected DateTime mCallDateTime;
		public DateTime CallDateTime {
			get { return mCallDateTime; }
			set { mCallDateTime = value; }
		}

		protected string mLine;
		public string Line {
			get { return mLine; }
			set { mLine = value; }
		}

		protected string mStation;
		public string Station {
			get { return mStation; }
			set { mStation = value; }
		}

		protected CallTypes mType;
		public CallTypes Type {
			get { return mType; }
			set { mType = value; }
		}

		protected CallResults mResult;
		public CallResults Result {
			get { return mResult; }
			set { mResult = value; }
		}

		protected string mCalledId;
		public string CalledId {
			get { return mCalledId; }
			set { mCalledId = value; }
		}

		protected string mCallerId;
		public string CallerId {
			get { return mCallerId; }
			set { mCallerId = value; }
		}

		protected TimeSpan mRingDuration;
		public TimeSpan RingDuration {
			get { return mRingDuration; }
			set { mRingDuration = value; }
		}

		protected TimeSpan mHoldDuration;
		public TimeSpan HoldDuration {
			get { return mHoldDuration; }
			set { mHoldDuration = value; }
		}

		protected TimeSpan mCallDuration;
		public TimeSpan CallDuration {
			get { return mCallDuration; }
			set { mCallDuration = value; }
		}

        public int RingDurationInSecs {
            get { return (int)mRingDuration.TotalSeconds; }
        }

        public int HoldDurationInSecs {
            get { return (int)mHoldDuration.TotalSeconds; }
        }

        public int CallDurationInSecs {
            get { return (int)mCallDuration.TotalSeconds; }
        }

        public string ResultText {
            get {
                switch ( mResult) {
                    case CallResults.Abandoned:
                        return "A";
                    case CallResults.NoAnswer:
                        return "N";
                    case CallResults.Transferred:
                        return "T";
                    case CallResults.Released:
                        return "R";
                    default:
                        return "U";
                }
            }
        }

        public string TypeText {
            get {
                switch ( mType) {
                    case CallTypes.FromTransfer:
                        return "F";
                    case CallTypes.Incoming:
                        return "I";
                    case CallTypes.Outgoing:
                        return "O";
                    default:
                        return "U";
                }
            }
        }
	}

    public class CallComparer : IComparer {
        private string mSortField;
        private int mSortType;

        public CallComparer(string strField, int sortOrder)
        {
            mSortField = strField;
            mSortType = sortOrder;
        }

        public int Compare(Object x, Object y)
        {
            if ((x == null) || (y == null))
                return 0;
            int intRet = 0;
            switch (mSortField)
            {
              case "StationThenTime":
                    intRet = ((Call)x).Station.CompareTo(((Call)y).Station);
                    if ( intRet == 0 )
                        intRet = ((Call)x).CallDateTime.CompareTo(((Call)y).CallDateTime);
                    break;
                default:
                    intRet = ((Call)x).CallDateTime.CompareTo(((Call)y).CallDateTime);
                    break;
            }
            if (mSortType == 1)
            {
                intRet = 0 - intRet;
            }
            return intRet;
        }
    }
}
