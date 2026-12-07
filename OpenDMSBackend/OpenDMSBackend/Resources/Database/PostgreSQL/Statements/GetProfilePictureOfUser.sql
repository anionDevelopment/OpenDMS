select "PictureAsBase64", "MimeType", "LastRetrievalMoment"
	from "UserProfilePictures"
	where "UserId"=@UserId;
