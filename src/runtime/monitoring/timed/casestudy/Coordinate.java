package runtime.monitoring.timed.casestudy;

import java.util.Objects;

public class Coordinate {
	private String coordinate;
	
	public Coordinate(Destination destination) {
		coordinate = destination.toString();
	}
	
	public Coordinate(String destination) {
		coordinate = destination;
	}
	
	public Coordinate() {
		coordinate = Destination.INITIAL_COORDINATE.toString();
	}

	public String getCoordinate() {
		return coordinate;
	}

	@Override
	public String toString() {
		return coordinate;
	}

	@Override
	public int hashCode() {
		return Objects.hash(coordinate);
	}

	@Override
	public boolean equals(Object obj) {
		if (this == obj)
			return true;
		if (obj == null)
			return false;
		if (getClass() != obj.getClass())
			return false;
		Coordinate other = (Coordinate) obj;
		return Objects.equals(coordinate, other.coordinate);
	}
}
